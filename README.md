# SmartQueue — Növbə İdarəetmə Sistemi (Web API)

**SmartQueue**, **Onion Architecture** (Domain, Application, Persistence, WebApi) prinsipləri ilə **.NET 10** və **SQL Server** üzərində qurulmuş növbə idarəetmə Web API layihəsidir. Sistem eyni anda gələn sorğular zamanı rəqabət vəziyyətinin (*race condition*) qarşısını almaq üçün sətir səviyyəsində kilidləmə (*pessimistic row-level locking*) mexanizmindən istifadə edir.

---

## Layihə Arxitekturası

- **`SmartQueue.Domain`** — `QueueTicket` entity-si, `Status` enum-u (`waiting`, `serving`, `completed`) və domain status keçid məntiqi (`MarkAsServing()`).
- **`SmartQueue.Application`** — DTO-lar (`CreateTicketDTO`, `ResponseTicketDTO`), interfeyslər (`IQueueTicketService`, `IQueueTicketRepository`), `FluentValidation` validasiya qaydaları və biznes məntiqi (`QueueTicketService`).
- **`SmartQueue.Persistence`** — `SmartQueueDbContext`, Entity Framework Core konfiqurasiyaları/migration-lar və `UPDLOCK, ROWLOCK, READPAST` istifadə edən `QueueTicketRepository`.
- **`SmartQueue.WebApi`** — `QueueController`, `GlobalExceptionMiddleware`, Swagger / OpenAPI konfiqurasiyası və Dependency Injection qeydiyyatları (`Program.cs`).

---

## Əsas Xüsusiyyətlər

- **Paralel Çağırış Təhlükəsizliyi (`DequeueNextWaitingAsync`):** `ReadCommitted` tranzaksiyası daxilində `SELECT TOP 1 * FROM QueueTickets WITH (UPDLOCK, ROWLOCK, READPAST) WHERE Status = {0} ORDER BY CreatedAt ASC, Id ASC` sorğusu ilə növbədəki ilk gözləyən bilet təhlükəsiz şəkildə seçilir və `serving` vəziyyətinə keçirilir.
- **Sıra (`Position`) Hesablanması:** `waiting` statusundakı biletlər üçün növbədəki sıra (`1, 2, 3...`) hesablanır; `serving` statusuna keçmiş bilet üçün `position` dəyəri `null` olur.
- **Mərkəzləşdirilmiş Xəta İdarəetməsi:** `GlobalExceptionMiddleware` vasitəsilə `KeyNotFoundException` -> `404 Not Found`, `InvalidOperationException` -> `400 Bad Request`, gözlənilməz xətalar isə `500 Internal Server Error` JSON formatında qaytarılır.

---

## Eşzamanlılıq (Concurrency) və Eyni Müştərinin İki Dəfə Çağırılmasının Qarşısının Alınması

İki operator eyni anda `POST /api/queue/next` endpoint-inə sorğu göndərdikdə *race condition* baş verərək eyni `waiting` biletin iki dəfə `serving` statusuna keçirilməsi və ya iki fərqli operatora yönləndirilməsi riski yaranır. Bu problemin qarşısı **SmartQueue** layihəsində aşağıdakı yanaşmalarla alınır:

### 1. Verilənlər Bazası Tranzaksiyası (`ReadCommitted` Transaction)
`DequeueNextWaitingAsync` əməliyyatı açıq tranzaksiya daxilində icra olunur. Seçim, statusun `serving` edilməsi (`MarkAsServing()`) və dəyişikliklərin bazaya yazılması (`SaveChangesAsync`) vahid atomar blok kimi tamamlanır; xəta baş verdikdə `RollbackAsync` ilə bütün dəyişikliklər geri qaytarılır.

### 2. Sətir Səviyyəsində Kilidləmə (`UPDLOCK, ROWLOCK, READPAST`)
SQL Server sorğusunda `WITH (UPDLOCK, ROWLOCK, READPAST)` ipucları istifadə olunur:
- **`UPDLOCK`**: Seçilən ilk `waiting` sətir üzərində update kilidi qoyur ki, ikinci sorğu həmin sətri oxuyub eyni anda yeniləməyə çalışmasın.
- **`ROWLOCK`**: Kilidin mümkün olduqca cədvəl və ya səhifə səviyyəsində deyil, sətir səviyyəsində tətbiq olunmasını təmin edir.
- **`READPAST`**: Artıq başqa tranzaksiya tərəfindən kilidlənmiş sətirləri gözləmədən ötürür və növbədəki növbəti uyğun `waiting` bileti seçir — bu da həm bloklanmanı azaldır, həm də paralel çağırışlarda məhsuldarlığı artırır.

### 3. Domain Səviyyəsində Status Yoxlaması və Optimistic Concurrency (Alternativ / Tamamlayıcı Qat)
- **`QueueTicket.MarkAsServing()`**: Yalnız `Status == Status.waiting` olduqda keçidə icazə verir; əks halda `InvalidOperationException` ataraq təkrar emalı bloklayır.
- **Optimistic Locking (`RowVersion` / `[Timestamp]`)**: Əlavə müdafiə qatı kimi `QueueTicket` entity-sinə `RowVersion` (`byte[]`) sütunu əlavə edilə bilər. Eyni sətir iki fərqli oxunuşda götürülüb fərqli vaxtlarda yenilənməyə çalışılarsa, EF Core `DbUpdateConcurrencyException` ataraq köhnəlmiş məlumatın üzərinə yazılmasının qarşısını alır.

---

## API Endpoint-ləri

- `POST /api/queue` — Növbəyə yeni bilet əlavə edir (`201 Created` / `400 Bad Request`)
- `GET /api/queue` — Gözləyən növbə siyahısını sıra nömrələri ilə qaytarır (`200 OK`)
- `GET /api/queue/{id}` — Seçilmiş biletin məlumatını və cari sırasını qaytarır (`200 OK` / `404 Not Found`)
- `POST /api/queue/next` — Növbədəki ilk gözləyən bileti çağırır (`200 OK` / `404 Not Found`)
- `DELETE /api/queue/{id}` — Bileti silir (`204 No Content` / `404 Not Found`)

---

## İşə Salma

1. `SmartQueue.WebApi/appsettings.json` faylında `ConnectionStrings:DefaultConnection` dəyərini yoxlayın.
2. Migration-ları bazaya tətbiq edin:
   ```powershell
   Update-Database -Project SmartQueue.Persistence -StartupProject SmartQueue.WebApi