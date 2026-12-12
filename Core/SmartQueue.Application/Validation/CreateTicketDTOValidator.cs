using FluentValidation;
using SmartQueue.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartQueue.Application.Validation
{
    public class CreateTicketDTOValidator : AbstractValidator<CreateTicketDTO>
    {
        public CreateTicketDTOValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Müştərinin adı boş ola bilməz.")
                .Must(name => !string.IsNullOrWhiteSpace(name)).WithMessage("Müştərinin adı yalnız boşluqlardan ibarət ola bilməz.")
                .MinimumLength(2).WithMessage("Müştərinin adı ən azı 2 simvol olmalıdır.")
                .MaximumLength(100).WithMessage("Müştərinin adı 100 simvoldan uzun ola bilməz.");
        }
    }
}
