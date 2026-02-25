Console.WriteLine("Ingrese Nombre del Estudiante");
string nombreestudiante = Console.ReadLine();
Console.WriteLine("Ingrese la nota");
double nota = double.Parse(Console.ReadLine());
    if (nota >=70)
{
        Console.WriteLine("Aprobado" +nombreestudiante);
}
if (nota < 70)
{
    Console.WriteLine("Reprobado");
}