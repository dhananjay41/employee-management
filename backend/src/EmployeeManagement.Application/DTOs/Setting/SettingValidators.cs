using FluentValidation;

namespace EmployeeManagement.Application.DTOs.Setting;

public class UpdateSettingDtoValidator : AbstractValidator<UpdateSettingDto>
{
    public UpdateSettingDtoValidator()
    {
        RuleFor(x => x.Key).NotEmpty().WithMessage("Setting key is required.");
        RuleFor(x => x.Value).NotNull().WithMessage("Setting value cannot be null.");
    }
}

public class UpdateSettingsBatchDtoValidator : AbstractValidator<UpdateSettingsBatchDto>
{
    public UpdateSettingsBatchDtoValidator()
    {
        RuleFor(x => x.Settings).NotEmpty().WithMessage("At least one setting must be updated.");
        RuleForEach(x => x.Settings).SetValidator(new UpdateSettingDtoValidator());
    }
}
