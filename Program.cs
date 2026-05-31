int numeroFactura = 0;
string cedulaCliente;
string nombreCliente;
byte localidad;
string nombreLocalidad;
byte cantidadEntrada;
float precioEntrada;
int cargosServicio = 1000;
float subtotal;
float totalPagar;
int cantidadEntrada1Vendida = 0, cantidadEntrada2Vendida = 0, cantidadEntrada3Vendida = 0;
float acumuladoEntrada1Vendida = 0, acumuladoEntrada2Vendida = 0, acumuladoEntrada3Vendida = 0;
char validacion;

do
{
    numeroFactura++;
    Console.WriteLine("Numero de Cedula del cliente: ");
    cedulaCliente = Console.ReadLine();
    Console.WriteLine("Nombre del cliente: ");
    nombreCliente = Console.ReadLine();
    Console.WriteLine("Localidad 1- Sol Norte/Sur 2- Sombra Este/Oeste 3-Preferencial: ");
    localidad = byte.Parse(Console.ReadLine());
    while (true)
    {
        Console.WriteLine("Cantidad de entradas: (max 4)");
        cantidadEntrada = byte.Parse(Console.ReadLine());
        if (cantidadEntrada < 1 || cantidadEntrada > 4)
        {
            Console.WriteLine("Cantidad de entradas no valida, ingrese un valor entre 1 y 4.");
            continue;
        }
        else
        {
            break;
        }
    }

    if (localidad == 1)
    {
        precioEntrada = 10500;
        nombreLocalidad = "Sol Norte/Sur";
        subtotal = precioEntrada * cantidadEntrada;
        totalPagar = subtotal + cargosServicio;
        cantidadEntrada1Vendida += cantidadEntrada;
        acumuladoEntrada1Vendida += precioEntrada * cantidadEntrada;
    }
    else if (localidad == 2)
    {
        precioEntrada = 20500;
        nombreLocalidad = "Sombra Este/Oeste";
        subtotal = precioEntrada * cantidadEntrada;
        totalPagar = subtotal + cargosServicio;
        cantidadEntrada2Vendida += cantidadEntrada;
        acumuladoEntrada2Vendida += precioEntrada * cantidadEntrada;
    }
    else if (localidad == 3)
    {
        precioEntrada = 25500;
        nombreLocalidad = "Preferencial";
        subtotal = precioEntrada * cantidadEntrada;
        totalPagar = subtotal + cargosServicio;
        cantidadEntrada3Vendida += cantidadEntrada;
        acumuladoEntrada3Vendida += precioEntrada * cantidadEntrada;
    }
    else
    {
        Console.WriteLine("Localidad no valida");
        continue;
    }

    Console.WriteLine("");

    Console.WriteLine($" Numero de factura: {numeroFactura}");
    Console.WriteLine($" Cedula: {cedulaCliente}");
    Console.WriteLine($" Nombre comprador: {nombreCliente}");
    Console.WriteLine($" Localidad: {nombreLocalidad}");
    Console.WriteLine($" Cantidad entradas: {cantidadEntrada}");
    Console.WriteLine($" Subtotal: {subtotal}");
    Console.WriteLine($" Cargos por servicio: {cargosServicio}");
    Console.WriteLine($" Total a pagar: {totalPagar}");

    Console.WriteLine("");

    Console.WriteLine("Ingresar otra factura: (s/n)");
    validacion = char.Parse(Console.ReadLine());

    if (validacion == 'n' || validacion == 'N')
    {
        break;
    }

} while (true
);

Console.WriteLine("");
Console.WriteLine($"Cantidad Entradas Localidad Sol Norte / Sur: {cantidadEntrada1Vendida}");
Console.WriteLine($"Acumulado Dinero Localidad Sol Norte/Sur: {acumuladoEntrada1Vendida}");
Console.WriteLine($"Cantidad Entradas Localidad Sombra Este/Oeste:: {cantidadEntrada2Vendida}");
Console.WriteLine($"Acumulado Dinero Localidad Sombra Este/Oeste: {acumuladoEntrada2Vendida}");
Console.WriteLine($"Cantidad Entradas Localidad Preferencial: {cantidadEntrada3Vendida}");
Console.WriteLine($"Acumulado Dinero Localidad Preferencial: {acumuladoEntrada3Vendida}");
Console.WriteLine("");