using System;

class Program
{
    static void Main()
    {
        // 1. Número positivo, negativo o cero
        Console.WriteLine("Ejercicio 1");
        Console.Write("Ingrese un número: ");
        double num1 = Convert.ToDouble(Console.ReadLine());

        if (num1 > 0)
            Console.WriteLine("Es positivo");
        else if (num1 < 0)
            Console.WriteLine("Es negativo");
        else
            Console.WriteLine("Es cero");

        // 2. Número par o impar
        Console.WriteLine("\nEjercicio 2");
        Console.Write("Ingrese un número entero: ");
        int num2 = Convert.ToInt32(Console.ReadLine());

        if (num2 % 2 == 0)
            Console.WriteLine("Es par");
        else
            Console.WriteLine("Es impar");

        // 3. Mayor de edad
        Console.WriteLine("\nEjercicio 3");
        Console.Write("Ingrese su edad: ");
        int edad = Convert.ToInt32(Console.ReadLine());

        if (edad >= 18)
            Console.WriteLine("Es mayor de edad");
        else
            Console.WriteLine("Es menor de edad");

        // 4. Múltiplo de 5
        Console.WriteLine("\nEjercicio 4");
        Console.Write("Ingrese un número: ");
        int num4 = Convert.ToInt32(Console.ReadLine());

        if (num4 % 5 == 0)
            Console.WriteLine("Es múltiplo de 5");
        else
            Console.WriteLine("No es múltiplo de 5");

        // 5. Descuento por edad
        Console.WriteLine("\nEjercicio 5");
        Console.Write("Ingrese su edad: ");
        int edad5 = Convert.ToInt32(Console.ReadLine());

        if (edad5 > 60)
            Console.WriteLine("Aplica para el descuento del 50%");
        else
            Console.WriteLine("No aplica para el descuento");

        // 6. Calificación aprobatoria
        Console.WriteLine("\nEjercicio 6");
        Console.Write("Ingrese la calificación: ");
        double cal6 = Convert.ToDouble(Console.ReadLine());

        if (cal6 >= 60)
            Console.WriteLine("Aprobó");
        else
            Console.WriteLine("Reprobó");

        // 7. Día de la semana
        Console.WriteLine("\nEjercicio 7");
        Console.Write("Ingrese un número del 1 al 7: ");
        int dia = Convert.ToInt32(Console.ReadLine());

        switch (dia)
        {
            case 1: Console.WriteLine("Lunes"); break;
            case 2: Console.WriteLine("Martes"); break;
            case 3: Console.WriteLine("Miércoles"); break;
            case 4: Console.WriteLine("Jueves"); break;
            case 5: Console.WriteLine("Viernes"); break;
            case 6: Console.WriteLine("Sábado"); break;
            case 7: Console.WriteLine("Domingo"); break;
            default: Console.WriteLine("Número inválido"); break;
        }

        // 8. Mayor entre dos números
        Console.WriteLine("\nEjercicio 8");
        Console.Write("Ingrese el primer número: ");
        double a8 = Convert.ToDouble(Console.ReadLine());
        Console.Write("Ingrese el segundo número: ");
        double b8 = Convert.ToDouble(Console.ReadLine());

        if (a8 > b8)
            Console.WriteLine("El mayor es: " + a8);
        else if (b8 > a8)
            Console.WriteLine("El mayor es: " + b8);
        else
            Console.WriteLine("Son iguales");

        // 9. Mayor entre tres números
        Console.WriteLine("\nEjercicio 9");
        Console.Write("Ingrese el primer número: ");
        double a9 = Convert.ToDouble(Console.ReadLine());
        Console.Write("Ingrese el segundo número: ");
        double b9 = Convert.ToDouble(Console.ReadLine());
        Console.Write("Ingrese el tercer número: ");
        double c9 = Convert.ToDouble(Console.ReadLine());

        double mayor = a9;

        if (b9 > mayor) mayor = b9;
        if (c9 > mayor) mayor = c9;

        Console.WriteLine("El mayor es: " + mayor);

        // 10. Clasificación de ángulos
        Console.WriteLine("\nEjercicio 10");
        Console.Write("Ingrese un ángulo: ");
        double angulo = Convert.ToDouble(Console.ReadLine());

        if (angulo < 90)
            Console.WriteLine("Ángulo agudo");
        else if (angulo == 90)
            Console.WriteLine("Ángulo recto");
        else if (angulo > 90 && angulo < 180)
            Console.WriteLine("Ángulo obtuso");
        else if (angulo == 180)
            Console.WriteLine("Ángulo llano");
        else
            Console.WriteLine("Ángulo fuera de clasificación");

        // 11. Cálculo de impuestos
        Console.WriteLine("\nEjercicio 11");
        Console.Write("Ingrese su salario mensual: ");
        double salario = Convert.ToDouble(Console.ReadLine());
        double impuesto = 0;

        if (salario < 10000)
            impuesto = 0;
        else if (salario <= 30000)
            impuesto = salario * 0.10;
        else
            impuesto = salario * 0.20;

        Console.WriteLine("Impuesto a pagar: " + impuesto);

        // 12. Clasificación de números
        Console.WriteLine("\nEjercicio 12");
        Console.Write("Ingrese el primer número: ");
        int n12a = Convert.ToInt32(Console.ReadLine());
        Console.Write("Ingrese el segundo número: ");
        int n12b = Convert.ToInt32(Console.ReadLine());
        Console.Write("Ingrese el tercer número: ");
        int n12c = Convert.ToInt32(Console.ReadLine());

        if (n12a > 0 && n12b > 0 && n12c > 0)
            Console.WriteLine("Todos son positivos");
        else if (n12a < 0 && n12b < 0 && n12c < 0)
            Console.WriteLine("Todos son negativos");
        else if (n12a == 0 || n12b == 0 || n12c == 0)
            Console.WriteLine("Hay ceros");
        else
            Console.WriteLine("Son mixtos");

        // 13. Año bisiesto
        Console.WriteLine("\nEjercicio 13");
        Console.Write("Ingrese un año: ");
        int anio = Convert.ToInt32(Console.ReadLine());

        if ((anio % 4 == 0 && anio % 100 != 0) || (anio % 400 == 0))
            Console.WriteLine("Es bisiesto");
        else
            Console.WriteLine("No es bisiesto");

        // 14. Conversión de calificaciones
        Console.WriteLine("\nEjercicio 14");
        Console.Write("Ingrese la calificación: ");
        int cal14 = Convert.ToInt32(Console.ReadLine());

        if (cal14 >= 90 && cal14 <= 100)
            Console.WriteLine("A");
        else if (cal14 >= 80)
            Console.WriteLine("B");
        else if (cal14 >= 70)
            Console.WriteLine("C");
        else if (cal14 >= 60)
            Console.WriteLine("D");
        else if (cal14 >= 0)
            Console.WriteLine("F");
        else
            Console.WriteLine("Calificación inválida");

        // 15. Comparación de tres longitudes
        Console.WriteLine("\nEjercicio 15");
        Console.Write("Ingrese lado 1: ");
        double l1 = Convert.ToDouble(Console.ReadLine());
        Console.Write("Ingrese lado 2: ");
        double l2 = Convert.ToDouble(Console.ReadLine());
        Console.Write("Ingrese lado 3: ");
        double l3 = Convert.ToDouble(Console.ReadLine());

        if (l1 + l2 > l3 && l1 + l3 > l2 && l2 + l3 > l1)
            Console.WriteLine("Sí pueden formar un triángulo");
        else
            Console.WriteLine("No pueden formar un triángulo");

        // 16. Calculadora de descuentos
        Console.WriteLine("\nEjercicio 16");
        Console.Write("Ingrese el precio del producto: ");
        double precio16 = Convert.ToDouble(Console.ReadLine());
        double descuento = 0;

        if (precio16 < 50)
            descuento = 0;
        else if (precio16 <= 100)
            descuento = precio16 * 0.05;
        else
            descuento = precio16 * 0.10;

        Console.WriteLine("Descuento: " + descuento);
        Console.WriteLine("Precio final: " + (precio16 - descuento));

        // 17. Tipo de triángulo
        Console.WriteLine("\nEjercicio 17");
        Console.Write("Ingrese lado 1: ");
        double t1 = Convert.ToDouble(Console.ReadLine());
        Console.Write("Ingrese lado 2: ");
        double t2 = Convert.ToDouble(Console.ReadLine());
        Console.Write("Ingrese lado 3: ");
        double t3 = Convert.ToDouble(Console.ReadLine());

        if (t1 == t2 && t2 == t3)
            Console.WriteLine("Triángulo equilátero");
        else if (t1 == t2 || t1 == t3 || t2 == t3)
            Console.WriteLine("Triángulo isósceles");
        else
            Console.WriteLine("Triángulo escaleno");

        // 18. Evaluación de temperatura
        Console.WriteLine("\nEjercicio 18");
        Console.Write("Ingrese la temperatura en °C: ");
        double temp = Convert.ToDouble(Console.ReadLine());

        if (temp < 0)
            Console.WriteLine("Hace mucho frío");
        else if (temp <= 20)
            Console.WriteLine("Clima fresco");
        else if (temp <= 30)
            Console.WriteLine("Clima agradable");
        else
            Console.WriteLine("Hace mucho calor");

        // 19. Conversión de horas a turnos
        Console.WriteLine("\nEjercicio 19");
        Console.Write("Ingrese la hora (0-23): ");
        int hora = Convert.ToInt32(Console.ReadLine());

        if (hora >= 0 && hora <= 5)
            Console.WriteLine("Madrugada");
        else if (hora >= 6 && hora <= 11)
            Console.WriteLine("Mañana");
        else if (hora >= 12 && hora <= 17)
            Console.WriteLine("Tarde");
        else if (hora >= 18 && hora <= 23)
            Console.WriteLine("Noche");
        else
            Console.WriteLine("Hora inválida");

        // 20. Clasificación de IMC
        Console.WriteLine("\nEjercicio 20");
        Console.Write("Ingrese el peso en kg: ");
        double peso = Convert.ToDouble(Console.ReadLine());
        Console.Write("Ingrese la altura en metros: ");
        double altura = Convert.ToDouble(Console.ReadLine());

        double imc = peso / (altura * altura);
        Console.WriteLine("IMC: " + imc.ToString("F2"));

        if (imc < 18.5)
            Console.WriteLine("Bajo peso");
        else if (imc < 25)
            Console.WriteLine("Normal");
        else if (imc < 30)
            Console.WriteLine("Sobrepeso");
        else
            Console.WriteLine("Obesidad");
    }
}