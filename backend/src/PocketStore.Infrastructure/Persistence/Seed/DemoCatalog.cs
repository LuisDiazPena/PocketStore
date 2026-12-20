using PocketStore.Domain.ValueObjects;

namespace PocketStore.Infrastructure.Persistence.Seed;

/// <summary>
/// Demo vendors, customer and products, seeded only when <see cref="SeedOptions.DemoData"/> is true.
/// Every image id below was verified with an HTTP HEAD request (200, image/jpeg) before being committed.
/// </summary>
internal static class DemoCatalog
{
    public const string TechVendor = "tech";
    public const string HomeVendor = "home";

    public static readonly IReadOnlyList<DemoVendor> Vendors =
    [
        new(TechVendor, "vendor.tecnomundo@example.com", "Carlos", "Martínez", "TecnoMundo RD",
            "Electrónica, celulares y accesorios con garantía local."),
        new(HomeVendor, "vendor.casaestilo@example.com", "María", "Rodríguez", "Casa & Estilo",
            "Artículos para el hogar, cocina y moda casual."),
    ];

    public static readonly DemoCustomer Customer = new(
        "customer@example.com",
        "Ana",
        "Pérez",
        ShippingAddress.Create("Ana Pérez", "809-555-0123", "Av. Winston Churchill 1099", "Apto. 4B",
            "Santo Domingo", "Distrito Nacional", "10148"));

    public static readonly IReadOnlyList<DemoProduct> Products =
    [
        new(TechVendor, "Audio", "Audífonos inalámbricos SoundMax Pro", "SoundMax",
            "Audífonos over-ear con cancelación activa de ruido y 30 horas de batería.",
            ["1505740420928-5e560c06d30e", "1583394838336-acd977736f90"],
            [new("Conectividad", "Bluetooth 5.3"), new("Batería", "30 horas"), new("Cancelación de ruido", "Activa")],
            [new("TM-SMX-PRO-BLK", null, "Negro", null, 4950m, 25), new("TM-SMX-PRO-WHT", null, "Blanco", null, 4950m, 12)]),
        new(TechVendor, "Audio", "Bocina Bluetooth PulseBox Mini", "PulseBox",
            "Bocina portátil resistente al agua (IPX7) con sonido de 360 grados.",
            ["1608043152269-423dbba4e7e1"],
            [new("Resistencia", "IPX7"), new("Batería", "12 horas")],
            [new("TM-PBX-MINI-BLU", null, "Azul", null, 2450m, 40), new("TM-PBX-MINI-BLK", null, "Negro", null, 2450m, 35),
             new("TM-PBX-MINI-RED", null, "Rojo", null, 2450m, 0)]),
        new(TechVendor, "Celulares", "Smartphone Nova X12", "Nova",
            "Pantalla AMOLED de 6.5\", cámara triple de 50 MP y carga rápida de 45 W.",
            ["1511707171634-5f897ff02aa9"],
            [new("Pantalla", "6.5\" AMOLED 120 Hz"), new("Cámara", "50 MP + 12 MP + 8 MP"), new("Batería", "5000 mAh")],
            [new("TM-NVX12-128-BLK", null, "Negro", "128 GB", 24900m, 15), new("TM-NVX12-256-BLK", null, "Negro", "256 GB", 28900m, 8),
             new("TM-NVX12-128-BLU", null, "Azul", "128 GB", 24900m, 10)]),
        new(TechVendor, "Computadoras", "Laptop UltraBook Air 14", "Zentek",
            "Laptop ultraligera de 14\" con procesador de 8 núcleos y SSD NVMe.",
            ["1496181133206-80ce9b88a853", "1517336714731-489689fd1ca8"],
            [new("Pantalla", "14\" FHD IPS"), new("Peso", "1.2 kg"), new("Sistema", "Windows 11 Home")],
            [new("TM-UBA14-8-256", null, null, "8 GB / 256 GB", 42500m, 6), new("TM-UBA14-16-512", null, null, "16 GB / 512 GB", 54900m, 4)]),
        new(TechVendor, "Computadoras", "Laptop Creator Pro 15", "Zentek",
            "Laptop de 15.6\" para diseño y edición con gráficos dedicados.",
            ["1593642632559-0c6d3fc62b89"],
            [new("Pantalla", "15.6\" 2K"), new("Gráficos", "Dedicados 6 GB")],
            [new("TM-CRP15-32-1T", null, null, "32 GB / 1 TB", 89900m, 3)]),
        new(TechVendor, "Relojes inteligentes", "Reloj inteligente FitPulse 3", "FitPulse",
            "Monitoreo de ritmo cardíaco, oxígeno en sangre, GPS y 7 días de batería.",
            ["1546868871-7041f2a55e12"],
            [new("GPS", "Integrado"), new("Resistencia al agua", "5 ATM")],
            [new("TM-FP3-S-BLK", "S", "Negro", null, 6950m, 20), new("TM-FP3-L-BLK", "L", "Negro", null, 6950m, 18),
             new("TM-FP3-S-SLV", "S", "Plateado", null, 7250m, 9), new("TM-FP3-L-SLV", "L", "Plateado", null, 7250m, 7)]),
        new(HomeVendor, "Cocina", "Cafetera de goteo AromaPlus 12 tazas", "AromaPlus",
            "Cafetera programable con jarra de vidrio y función de mantener caliente.",
            ["1495474472287-4d71bcdd2085"],
            [new("Capacidad", "12 tazas"), new("Programable", "Sí")],
            [new("CE-ARP-12", null, null, null, 3250m, 30)]),
        new(HomeVendor, "Cocina", "Juego de sartenes antiadherentes (3 piezas)", "CocinaFácil",
            "Sartenes de 20, 24 y 28 cm con recubrimiento cerámico libre de PFOA.",
            ["1556911220-bff31c812dba"],
            [new("Piezas", "3"), new("Material", "Aluminio con recubrimiento cerámico")],
            [new("CE-CF-SART3", null, null, null, 2890m, 22)]),
        new(HomeVendor, "Muebles", "Silla de comedor nórdica", "NordHaus",
            "Silla de diseño escandinavo con patas de madera de haya.",
            ["1503602642458-232111445657"],
            [new("Material", "Polipropileno y haya"), new("Carga máxima", "120 kg")],
            [new("CE-NH-SILLA-WHT", null, "Blanco", null, 3950m, 16), new("CE-NH-SILLA-GRY", null, "Gris", null, 3950m, 14),
             new("CE-NH-SILLA-NAT", null, "Natural", null, 4150m, 5)]),
        new(HomeVendor, "Muebles", "Sofá de 3 plazas Confort", "NordHaus",
            "Sofá tapizado en tela con cojines desenfundables.",
            ["1555041469-a586c61ea9bc"],
            [new("Medidas", "210 × 85 × 90 cm"), new("Tapizado", "Tela lavable")],
            [new("CE-NH-SOFA3-GRY", null, "Gris", null, 32500m, 3), new("CE-NH-SOFA3-BLU", null, "Azul", null, 32500m, 2)]),
        new(HomeVendor, "Calzado", "Tenis deportivos RunFlex", "RunFlex",
            "Tenis ligeros para correr con suela amortiguada.",
            ["1542291026-7eec264c27ff"],
            [new("Uso", "Running"), new("Suela", "EVA amortiguada")],
            [new("CE-RF-40", "40", "Rojo", null, 3450m, 10), new("CE-RF-41", "41", "Rojo", null, 3450m, 12),
             new("CE-RF-42", "42", "Rojo", null, 3450m, 0), new("CE-RF-43", "43", "Rojo", null, 3450m, 6)]),
        new(HomeVendor, "Ropa", "Camiseta de algodón básica", "Urbano",
            "Camiseta 100% algodón peinado, corte regular.",
            ["1521572163474-6864f9cf17ab"],
            [new("Material", "100% algodón"), new("Corte", "Regular")],
            [new("CE-URB-TEE-S", "S", "Blanco", null, 650m, 50), new("CE-URB-TEE-M", "M", "Blanco", null, 650m, 60),
             new("CE-URB-TEE-L", "L", "Blanco", null, 650m, 45), new("CE-URB-TEE-XL", "XL", "Blanco", null, 650m, 30)]),
        new(HomeVendor, "Accesorios de moda", "Lentes de sol Classic", "Solaris",
            "Lentes de sol polarizados con protección UV400.",
            ["1572635196237-14b3f281503f"],
            [new("Protección", "UV400"), new("Lentes", "Polarizados")],
            [new("CE-SOL-CLS", null, "Negro", null, 1850m, 25)]),
    ];

    /// <summary>
    /// Builds the CDN URL for a verified Unsplash photo id.
    /// </summary>
    public static string ImageUrl(string photoId) =>
        $"https://images.unsplash.com/photo-{photoId}?w=800&q=80&auto=format&fit=crop";

    internal sealed record DemoVendor(
        string Key,
        string Email,
        string FirstName,
        string LastName,
        string StoreName,
        string Description);

    internal sealed record DemoCustomer(string Email, string FirstName, string LastName, ShippingAddress Address);

    internal sealed record DemoSpec(string Key, string Value);

    internal sealed record DemoProduct(
        string VendorKey,
        string CategoryName,
        string Name,
        string Brand,
        string Description,
        string[] ImageIds,
        DemoSpec[] Specifications,
        VariantSpec[] Variants);
}
