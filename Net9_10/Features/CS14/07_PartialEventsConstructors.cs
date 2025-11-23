using System.ComponentModel.DataAnnotations;

namespace Net9_10.Features.CS14;

public sealed class PartialEventsConstructors(DemoRunner demo) : Runnable(demo, order: 7, group: "C# 14", description: "07. partial events and constructors")
{
    public override void Run()
    {
        Section("partial events and constructors");
        HighlightDecompiledCSharp(typeof(PersonWithValidation), decompilerSettingsBuilder: builder => builder.AlwaysUseBraces = false);
        HighlightDecompiledCSharp(typeof(ClassWithEvent));
    }
}

partial class ClassWithEvent
{
    public partial event EventHandler SomethingHappened;
}
partial class ClassWithEvent
{
    private EventHandler? _somethingHappened;

    public partial event EventHandler SomethingHappened
    {
        add
        {
            Console.WriteLine($"Adding handler: {value.Method.Name}");
            _somethingHappened += value;
        }
        remove
        {
            Console.WriteLine($"Removing handler: {value.Method.Name}");
            _somethingHappened -= value;
        }
    }

    public void OnSomethingHappened() => _somethingHappened?.Invoke(this, EventArgs.Empty);
}

partial class PersonWithValidation
{
    [StringLength(40)]
    [Required]
    public string Name { get; set; }

    [Range(0, 150)]
    public int Age { get; set; }

    [EmailAddress]
    public string Email { get; set; }

    public partial PersonWithValidation(string name, int age, string email);
}

//to be generated with codegen 
partial class PersonWithValidation
{
    public partial PersonWithValidation(string name, int age, string email)
    {
        // Required
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.", nameof(name));

        // StringLength(40)
        if (name.Length > 40)
            throw new ArgumentException("Name cannot exceed 40 characters.", nameof(name));

        // Range(0,150)
        if (age < 0 || age > 150)
            throw new ArgumentOutOfRangeException(nameof(age), "Age must be between 0 and 150.");

        // EmailAddress (simple manual pattern check)
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email is required.", nameof(email));
        if (!email.Contains('@') || email.StartsWith('@') || email.EndsWith('@'))
            throw new ArgumentException("Email must be a valid email address.", nameof(email));

        Name = name;
        Age = age;
        Email = email;
        //Validate();
    }

    /*private void Validate()
    {
        var context = new ValidationContext(this);
        var results = new List<System.ComponentModel.DataAnnotations.ValidationResult>();

        bool isValid = Validator.TryValidateObject(this, context, results, validateAllProperties: true);

        if (!isValid)
        {
            // Combine all validation errors into one exception message
            var messages = string.Join(Environment.NewLine, results.ConvertAll(r => r.ErrorMessage));
            throw new ValidationException($"Validation failed:{Environment.NewLine}{messages}");
        }
    }*/
}