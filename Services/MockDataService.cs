using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.SignalR;

namespace Blazor.Services;


public static class MockDataGenerator
{
    private const string NifLetters = "TRWAGMYFPDXBNJZSQVHLCKE";
    private const string CifControlLetters = "JABCDEFGHI";

    private static readonly string[] FirstNames =
    [
        "Lucía", "Mateo", "Sofía", "Martín", "Valeria", "Lucas", "Julia", "Hugo",
        "Emma", "Leo", "Olivia", "Daniel", "Carla", "Alejandro", "María", "Pablo",
        "Elena", "Álvaro", "Carmen", "Adrián", "Paula", "Diego", " Alba", "Javier"
    ];

    private static readonly string[] LastNames =
    [
        "García", "Rodríguez", "González", "Fernández", "López", "Martínez",
        "Sánchez", "Pérez", "Gómez", "Martín", "Jiménez", "Ruiz", "Hernández",
        "Díaz", "Moreno", "Muñoz", "Álvarez", "Romero", "Alonso", "Gutiérrez",
        "Navarro", "Torres", "Domínguez", "Vázquez", "Ramos", "Gil", "Ramírez"
    ];

    private static readonly string[] CompanyPrefixes =
    [
        "Soluciones", "Tecnologías", "Grupo", "Servicios", "Sistemas",
        "Logística", "Consultores", "Construcciones", "Proyectos", "Distribuciones",
        "Ibérica", "Levante", "Central", "Norte", "Sur"
    ];

    private static readonly string[] CompanyNouns =
    [
        "Albacete", "Mediterráneo", "Vértice", " Horizonte", " Delta",
        " Prisma", "Sigma", "Atlas", "Nexum", "Cima", "Raíz", "Boreal",
        "Alba", "Meridian", "Onda"
    ];

    private static readonly string[] LegalForms =
    [
        "S.L.", "S.A.", "S.L.U.", "S.Coop.", "S.L.L."
    ];

    private static readonly string[] CifOrgTypes =
    [
        "A", "B", "C", "D", "E", "F", "G", "H", "J", "N", "P", "Q", "R", "S", "U", "V", "W"
    ];

    // Poblaciones con prefijo postal real de 2 dígitos para mayor coherencia
    private static readonly (string City, string Province, string PostalPrefix)[] Locations =
    [
        ("Albacete", "Albacete", "02"),
        ("Hellín", "Albacete", "02"),
        ("Almansa", "Albacete", "02"),
        ("Villarrobledo", "Albacete", "02"),
        ("Madrid", "Madrid", "28"),
        ("Alcalá de Henares", "Madrid", "28"),
        ("Getafe", "Madrid", "28"),
        ("Barcelona", "Barcelona", "08"),
        ("Hospitalet de Llobregat", "Barcelona", "08"),
        ("Terrassa", "Barcelona", "08"),
        ("Valencia", "Valencia", "46"),
        ("Gandía", "Valencia", "46"),
        ("Alicante", "Alicante", "03"),
        ("Elche", "Alicante", "03"),
        ("Sevilla", "Sevilla", "41"),
        ("Málaga", "Málaga", "29"),
        ("Zaragoza", "Zaragoza", "50"),
        ("Murcia", "Murcia", "30"),
        ("Valladolid", "Valladolid", "47"),
        ("Bilbao", "Vizcaya", "48")
    ];

    private static readonly string[] StreetTypes =
    [
        "Calle", "Avenida", "Paseo", "Plaza", "Camino", "Ronda"
    ];

    private static readonly string[] StreetNames =
    [
        "Mayor", "del Rosario", "de la Constitución", "Real", "de Castilla",
        "del Parque", "de los Molinos", "de Goya", "Cervantes", "San Juan"
    ];

    /// <summary>
    /// Genera un NIF español de 8 dígitos y letra de control válida.
    /// </summary>
    public static string GenerateNif()
    {
        int number = Random.Shared.Next(10_000_000, 99_999_999);
        char letter = NifLetters[number % 23];
        return $"{number:D8}{letter}";
    }

    /// <summary>
    /// Genera un CIF español (1 letra de tipo + 7 dígitos + carácter de control).
    /// </summary>
    public static string GenerateCif()
    {
        string orgType = CifOrgTypes[Random.Shared.Next(CifOrgTypes.Length)];
        int body = Random.Shared.Next(1_000_000, 9_999_999);
        string bodyStr = body.ToString("D7");

        int evenSum = 0;
        int oddSum = 0;

        for (int i = 0; i < bodyStr.Length; i++)
        {
            int digit = bodyStr[i] - '0';
            if ((i + 1) % 2 == 0)
            {
                evenSum += digit;
            }
            else
            {
                int doubled = digit * 2;
                oddSum += (doubled / 10) + (doubled % 10);
            }
        }

        int total = evenSum + oddSum;
        int units = total % 10;
        int controlDigit = units == 0 ? 0 : 10 - units;
        char controlLetter = CifControlLetters[controlDigit];

        // A, B, E, H suelen aceptar dígito; K, P, Q, S, N, W letra; el resto puede variar
        return orgType switch
        {
            "A" or "B" or "E" or "H" => $"{orgType}{bodyStr}{controlDigit}",
            "K" or "P" or "Q" or "S" or "N" or "W" => $"{orgType}{bodyStr}{controlLetter}",
            _ => Random.Shared.Next(2) == 0
                ? $"{orgType}{bodyStr}{controlDigit}"
                : $"{orgType}{bodyStr}{controlLetter}"
        };
    }

    public static string GenerateFirstName() =>
        FirstNames[Random.Shared.Next(FirstNames.Length)].Trim();

    public static string GenerateLastName() =>
        LastNames[Random.Shared.Next(LastNames.Length)].Trim();

    public static string GenerateFullName(bool twoLastNames = true)
    {
        string first = GenerateFirstName();
        string last1 = GenerateLastName();
        if (!twoLastNames)
        {
            return $"{first} {last1}";
        }

        string last2 = GenerateLastName();
        return $"{first} {last1} {last2}";
    }

    public static string GenerateCompanyName(bool includeLegalForm = true)
    {
        string prefix = CompanyPrefixes[Random.Shared.Next(CompanyPrefixes.Length)].Trim();
        string noun = CompanyNouns[Random.Shared.Next(CompanyNouns.Length)].Trim();
        string baseName = $"{prefix} {noun}";

        if (!includeLegalForm)
        {
            return baseName;
        }

        string legalForm = LegalForms[Random.Shared.Next(LegalForms.Length)];
        return $"{baseName} {legalForm}";
    }

    public static LocationData GenerateLocation()
    {
        var item = Locations[Random.Shared.Next(Locations.Length)];
        string postalCode = GeneratePostalCode(item.PostalPrefix);
        return new LocationData(item.City, item.Province, postalCode);
    }

    public static string GeneratePostalCode(string? provincePrefix = null)
    {
        string prefix = string.IsNullOrWhiteSpace(provincePrefix)
            ? Locations[Random.Shared.Next(Locations.Length)].PostalPrefix
            : provincePrefix.PadLeft(2, '0')[..2];

        int localCode = Random.Shared.Next(1, 999);
        return $"{prefix}{localCode:D3}";
    }

    public static string GenerateAddress()
    {
        string type = StreetTypes[Random.Shared.Next(StreetTypes.Length)];
        string name = StreetNames[Random.Shared.Next(StreetNames.Length)];
        int number = Random.Shared.Next(1, 150);
        return $"{type} {name}, {number}";
    }

    public static string GeneratePhone()
    {
        int firstDigit = Random.Shared.Next(6, 8); // 6 o 7 para móviles habituales
        int rest = Random.Shared.Next(10_000_000, 99_999_999);
        return $"{firstDigit}{rest}";
    }

    public static string GenerateEmail(string fullName, string? domain = null)
    {
        string normalized = RemoveDiacritics(fullName)
            .ToLowerInvariant()
            .Trim();

        string[] parts = normalized.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        string localPart = parts.Length >= 2
            ? $"{parts[0]}.{parts[1]}{Random.Shared.Next(1, 99)}"
            : $"{parts[0]}{Random.Shared.Next(1, 999)}";

        string chosenDomain = domain ?? (Random.Shared.Next(2) == 0 ? "ejemplo.es" : "correo.es");
        return $"{localPart}@{chosenDomain}";
    }

    public static MockPerson GeneratePerson()
    {
        string fullName = GenerateFullName();
        var location = GenerateLocation();
        return new MockPerson(
            nif: GenerateNif(),
            fullName: fullName,
            email: GenerateEmail(fullName),
            phone: GeneratePhone(),
            address: GenerateAddress(),
            location: location
        );
    }

    public static MockCompany GenerateCompany()
    {
        string name = GenerateCompanyName();
        var location = GenerateLocation();
        string domain = ToSlug(name) + ".es";
        return new MockCompany(
            cif: GenerateCif(),
            name: name,
            email: $"contacto@{domain}",
            phone: GeneratePhone(),
            address: GenerateAddress(),
            location: location
        );
    }

    public static IReadOnlyList<MockPerson> GeneratePeople(int count) =>
        Enumerable.Range(0, count).Select(_ => GeneratePerson()).ToList();

    public static IReadOnlyList<MockCompany> GenerateCompanies(int count) =>
        Enumerable.Range(0, count).Select(_ => GenerateCompany()).ToList();

    private static string RemoveDiacritics(string text)
    {
        string formD = text.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(formD.Length);

        foreach (char ch in formD)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
            {
                sb.Append(ch);
            }
        }

        return sb.ToString().Normalize(NormalizationForm.FormC).Replace('ñ', 'n');
    }

    private static string ToSlug(string text)
    {
        string clean = RemoveDiacritics(text).ToLowerInvariant();
        var sb = new StringBuilder(clean.Length);

        foreach (char ch in clean)
        {
            if (char.IsLetterOrDigit(ch))
            {
                sb.Append(ch);
            }
        }

        return sb.Length > 0 ? sb.ToString() : "empresa";
    }
}

public class LocationData
{
    public string City { get; set; } = string.Empty;
    public string Province { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;

    public LocationData()
    {
    }

    public LocationData(string city, string province, string postalCode)
    {
        City = city;
        Province = province;
        PostalCode = postalCode;
    }
}

public class MockPerson
{
    public string Nif { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public LocationData Location { get; set; } = new();

    public MockPerson()
    {
    }

    public MockPerson(
        string nif,
        string fullName,
        string email,
        string phone,
        string address,
        LocationData location)
    {
        Nif = nif;
        FullName = fullName;
        Email = email;
        Phone = phone;
        Address = address;
        Location = location;
    }
}

public class MockCompany
{
    public string Cif { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public LocationData Location { get; set; } = new();

    public MockCompany()
    {
    }

    public MockCompany(
        string cif,
        string name,
        string email,
        string phone,
        string address,
        LocationData location)
    {
        Cif = cif;
        Name = name;
        Email = email;
        Phone = phone;
        Address = address;
        Location = location;
    }
}