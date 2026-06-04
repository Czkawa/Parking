using AppCore.Dtos.Tariffs;
using AppCore.Enums;
using FluentValidation;

namespace AppCore.Validators;

public class UpdateTariffValidator : AbstractValidator<UpdateTariffDto>
{
    public UpdateTariffValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nazwa taryfy jest wymagana.")
            .MaximumLength(50).WithMessage("Nazwa taryfy nie może przekraczać 50 znaków.");

        RuleFor(x => x.FreeMinutes)
            .GreaterThanOrEqualTo(0).WithMessage("Liczba darmowych minut nie może być ujemna.");

        RuleFor(x => x.HourlyRate)
            .GreaterThanOrEqualTo(0).WithMessage("Stawka godzinowa nie może być ujemna.");

        RuleFor(x => x.DailyMaxRate)
            .GreaterThanOrEqualTo(0).WithMessage("Maksymalna stawka dobowa nie może być ujemna.");

        RuleFor(x => x.Type)
            .Must(type => Enum.TryParse<TariffType>(type, out _))
            .WithMessage("Niepoprawny typ taryfy.");
    }
}
