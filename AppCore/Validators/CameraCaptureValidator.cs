using AppCore.Dtos.Camera;
using AppCore.Enums;
using FluentValidation;

namespace AppCore.Validators;

public class CameraCaptureValidator : AbstractValidator<CreateCameraCaptureDto>
{
    public CameraCaptureValidator()
    {
        RuleFor(x => x.LicensePlate)
            .NotEmpty().WithMessage("Numer rejestracyjny jest wymagany.")
            .MaximumLength(15).WithMessage("Numer rejestracyjny nie może przekraczać 15 znaków.");

        RuleFor(x => x.Brand)
            .NotEmpty().WithMessage("Marka pojazdu jest wymagana.")
            .MaximumLength(30).WithMessage("Marka pojazdu nie może przekraczać 30 znaków.");

        RuleFor(x => x.Color)
            .NotEmpty().WithMessage("Kolor pojazdu jest wymagany.")
            .MaximumLength(20).WithMessage("Kolor pojazdu nie może przekraczać 20 znaków.");

        RuleFor(x => x.ImagePath)
            .MaximumLength(200).WithMessage("Ścieżka obrazu nie może przekraczać 200 znaków.")
            .When(x => !string.IsNullOrWhiteSpace(x.ImagePath));

        RuleFor(x => x.Type)
            .NotEmpty().WithMessage("Typ przejazdu jest wymagany.")
            .Must(type => Enum.TryParse<CaptureType>(type, out _))
            .WithMessage("Typ przejazdu musi być jedną z wartości CaptureType.");
    }
}
