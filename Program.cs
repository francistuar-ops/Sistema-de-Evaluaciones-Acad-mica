using System;
using Microsoft.Data.SqlClient;

string cadena = @"Server=localhost;Database=SistemaEvaluaciones;Trusted_Connection=True;TrustServerCertificate=True;";

while (true)
{
    Console.Clear();

    Console.WriteLine("===== SISTEMA DE EVALUACIONES =====");
    Console.WriteLine("1. Insertar estudiante");
    Console.WriteLine("2. Mostrar estudiantes");
    Console.WriteLine("3. Eliminar estudiante");
    Console.WriteLine("4. Salir");
    Console.Write("Seleccione una opción: ");

    string op = Console.ReadLine();

    switch (op)
    {
        case "1":
            Insertar();
            break;

        case "2":
            Mostrar();
            break;

        case "3":
            Eliminar();
            break;

        case "4":
            return;

        default:
            Console.WriteLine("Opción incorrecta");
            break;
    }

    Console.WriteLine("\nPresione una tecla...");
    Console.ReadKey();
}

void Insertar()
{
    Console.Write("Cedula: ");
    string cedula = Console.ReadLine();

    Console.Write("Nombre: ");
    string nombre = Console.ReadLine();

    Console.Write("Carrera: ");
    string carrera = Console.ReadLine();

    SqlConnection cn = new SqlConnection(cadena);

    cn.Open();

    SqlCommand cmd = new SqlCommand(
        "INSERT INTO Estudiantes(Cedula,Nombres,Carrera) VALUES(@c,@n,@ca)", cn);

    cmd.Parameters.AddWithValue("@c", cedula);
    cmd.Parameters.AddWithValue("@n", nombre);
    cmd.Parameters.AddWithValue("@ca", carrera);

    cmd.ExecuteNonQuery();

    cn.Close();

    Console.WriteLine("Estudiante registrado.");
}

void Mostrar()
{
    SqlConnection cn = new SqlConnection(cadena);

    cn.Open();

    SqlCommand cmd = new SqlCommand("SELECT * FROM Estudiantes", cn);

    SqlDataReader dr = cmd.ExecuteReader();

    Console.WriteLine();

    while (dr.Read())
    {
        Console.WriteLine(
            dr["IdEstudiante"] + " - " +
            dr["Cedula"] + " - " +
            dr["Nombres"] + " - " +
            dr["Carrera"]);
    }

    cn.Close();
}

void Eliminar()
{
    Console.Write("ID del estudiante: ");

    int id = int.Parse(Console.ReadLine());

    SqlConnection cn = new SqlConnection(cadena);

    cn.Open();

    SqlCommand cmd = new SqlCommand(
        "DELETE FROM Estudiantes WHERE IdEstudiante=@id", cn);

    cmd.Parameters.AddWithValue("@id", id);

    cmd.ExecuteNonQuery();

    cn.Close();

    Console.WriteLine("Registro eliminado.");
}