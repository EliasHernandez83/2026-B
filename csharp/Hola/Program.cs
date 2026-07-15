namespace Hola;

class Program
{
    static void Main(string[] args)
    {
        int num1,num2,num3;
        int mayor,menor,medio;

        //Program p=new Program();
       // m.mensaje();
        //Console.WriteLine("Hello, World!");
        Console.WriteLine("Ingrese el numero 1:");
        num1=Convert.ToInt16(Console.ReadLine());
        Console.WriteLine("Ingrese el numero 2:");
        num2=Convert.ToInt16(Console.ReadLine());
        Console.WriteLine("Ingrese el numero 3:");
        num3=Convert.ToInt16(Console.ReadLine());

        if (num1>num2 && num1>num3)
        {
            mayor=num1;
            if(num2>num3)
            {
                medio=num2;
                menor = num3;
            }
            else
            {
                medio= num3;
                menor =num2;
            }
        } 
        else if(num2>num1 && num2>num3)
        {
            mayor=num2;
            if(num1>num3)
            {
                medio=num1;
                menor=num3;
            }
            else
            {
                medio=num3;
                menor=num1;
            }
        }
        else
        {
            mayor=num3;
            if(num1>num2)
            {
                medio=num1;
                
                menor=num2;
            }
            else
            {
                medio=num2;
                menor=num1;
            }
        }
        Console.WriteLine($"el mayo es {mayor}el medio es {medio} y el menor es {menor}");
    }
}
//dotnet new console -n Hola --use-program-main
//cd Hola
//dotnet run