
//vectores(variable multidimensional con espacios por posiciones lineales)
int[] vector = new int[7];
vector[0] = 1;
vector[1] = 2;
vector[2] = 3;
vector[3] = 4;
vector[4] = 5;
vector[5] = 6;
vector[6] = 7;


foreach (int i in vector)
{
    Console.WriteLine(i);
}

//matriz(variable que posee mas de una dimesion para almacenar datos)

string[,] matriz = new string[4, 4];
matriz [0, 0] = "enero";
matriz [0, 2] = "febrero";

for (int i = 0; i<4; i++)
{
    for (int j = 0; j < 4; j++)
    {
        Console.Write(matriz[i, j] + " ");
    }
    Console.WriteLine();
}

//actividad:crear calendario con los dias de la semana y los meses del año

Console.WriteLine("===calendario===:");

string[,] meses = new string[4,3];
meses[0, 0] = "enero";
meses[0, 1] = "febrero";
meses[0, 2] = "marzo";
meses[1, 0] = "abril";
meses[1, 1] = "mayo";
meses[1, 2] = "junio";
meses[2, 0] = "julio";
meses[2, 1] = "agosto";
meses[2, 2] = "septiembre";
meses[3, 0] = "octubre";
meses[3, 1] = "noviembre";
meses[3, 2] = "diciembre";

for (int i = 0; i < 4 ; i++)
{
    for (int j = 0; j < 3; j++)
    {
        Console.Write(meses[i, j] + " ");
    }
    Console.WriteLine();
}

bool menu = true;

while (menu)
{
    Console.WriteLine("ingrese el numero del mes que desea ver: ");
    int numero_mes = Convert.ToInt32(Console.ReadLine());
    if (numero_mes == 1)
    {
        Console.WriteLine("mes: enero");
    }
    else if (numero_mes == 2)
    {
        Console.WriteLine("mes: febrero");
    }
    else if (numero_mes == 3)
    {
        Console.WriteLine("mes: marzo");
    }
    else if (numero_mes == 4)
    {
        Console.WriteLine("mes: abril");
    }
    else if (numero_mes == 5)
    {
        Console.WriteLine("mes: mayo");
    }
    else if (numero_mes == 6)
    {
        Console.WriteLine("mes: junio");
    }
    else if (numero_mes == 7)
    {
        Console.WriteLine("mes: julio");
    }
    else if (numero_mes == 8)
    {
        Console.WriteLine("mes: agosto");
    }
    else if (numero_mes == 9)
    {
        Console.WriteLine("mes: septiembre");
    }
    else if (numero_mes == 10)
    {
        Console.WriteLine("mes: octubre");
    }
    else if (numero_mes == 11)
    {
        Console.WriteLine("mes: noviembre");
    }
    else if (numero_mes == 12)
    {
        Console.WriteLine("mes: diciembre");
    }
    else if (numero_mes == 0)
        menu = false;
}



int[] numero_dias = new int[7];
numero_dias[0] = 1;
numero_dias[1] = 2;
numero_dias[2] = 3;
numero_dias[3] = 4;
numero_dias[4] = 5;
numero_dias[5] = 6;
numero_dias[6] = 7;

foreach (int i in numero_dias)
{
    Console.WriteLine("vectores: " + i);
}
