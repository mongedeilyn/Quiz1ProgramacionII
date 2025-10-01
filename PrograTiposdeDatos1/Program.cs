float Ced = 0, Tipo = 0, Horas = 0, Precio = 0, SalarioOrd = 0, Aumento = 0, SalarioBru = 0, deduccion = 0, salarioNet = 0 , sumop = 0, sumtec = 0, sumpro = 0;
int cantidad = 0, cantidadOp = 0, cantidadTec = 0, cantidadProfe = 0;
string nombre = "";

Console.WriteLine("Digite la cantidad de empleados a valorar:");
cantidad = int.Parse(Console.ReadLine());

for (int i = 0; i < cantidad; i++)
{
    PedirDatos();
    Calcular();
    ResultadosIndividuales();
}

MostrarEstadisticasFinales(); // saca los promedios y totales hasta terminar todos los empleados

void PedirDatos()
{
    Console.WriteLine("\nDigite el nombre:");
    nombre = Console.ReadLine();

    Console.WriteLine("Digite la cédula:");
    Ced = float.Parse(Console.ReadLine());

    Console.WriteLine("Digite el tipo de empleado (1-Operario, 2-Técnico, 3-Profesional):");
    Tipo = float.Parse(Console.ReadLine());

    Console.WriteLine("Digite las horas trabajadas:");
    Horas = float.Parse(Console.ReadLine());

    Console.WriteLine("Digite el precio por hora:");
    Precio = float.Parse(Console.ReadLine());
}

void Calcular()
{
    SalarioOrd = Horas * Precio;

    switch ((int)Tipo)
    {
        case 1:
            Aumento = SalarioOrd * 0.15f;
            SalarioBru = SalarioOrd + Aumento;
            deduccion = SalarioBru * 0.0917f;
            salarioNet = SalarioBru - deduccion;
            cantidadOp++;
            sumop += salarioNet;
            break;

        case 2:
            Aumento = SalarioOrd * 0.10f;
            SalarioBru = SalarioOrd + Aumento;
            deduccion = SalarioBru * 0.0917f;
            salarioNet = SalarioBru - deduccion;
            cantidadTec++;
            sumtec += salarioNet;
            break;

        case 3:
            Aumento = SalarioOrd * 0.05f;
            SalarioBru = SalarioOrd + Aumento;
            deduccion = SalarioBru * 0.0917f;
            salarioNet = SalarioBru - deduccion;
            cantidadProfe++;
            sumpro += salarioNet;
            break;

        default:
            Console.WriteLine("Número inválido");
            break;
    }
}

void ResultadosIndividuales()
{
    Console.WriteLine(
        "\nResultado por empleado\n" +
        "Cédula: " + Ced + "\n" +
        "Nombre de empleado: " + nombre + "\n" +
        "Tipo de empleado: " + Tipo + "\n" +
        "Cantidad de horas: " + Horas + "\n" +
        "Precio por hora: " + Precio + "\n" +
        "Salario Ordinario: " + SalarioOrd + "\n" +
        "Aumento: " + Aumento + "\n" +
        "Salario Bruto: " + SalarioBru + "\n" +
        "Deducción CCSS: " + deduccion + "\n" +
        "Salario Neto: " + salarioNet
    );
}

void MostrarEstadisticasFinales()
{
    Console.WriteLine(
        "\nResultados Finales --- Promedios\n" +
        "Cantidad Empleados Tipo Operarios: " + cantidadOp + "\n" +
        "Acumulado Salario Neto para Operarios: " + sumop + "\n" +
        "Promedio Salario Neto para Operarios: " + (sumop / cantidadOp) + "\n\n" +
        "Cantidad Empleados Tipo Técnico: " + cantidadTec + "\n" +
        "Acumulado Salario Neto para Técnicos: " + sumtec + "\n" +
        "Promedio Salario Neto para Técnicos: " + (sumtec / cantidadTec) + "\n\n" +
        "Cantidad Empleados Tipo Profesional: " + cantidadProfe + "\n" +
        "Acumulado Salario Neto para Profesionales: " + sumpro + "\n" +
        "Promedio Salario Neto para Profesionales: " + (sumpro / cantidadProfe)
    );
}

