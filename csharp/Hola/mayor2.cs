
/*
Desarrollar un program que lea por teclado tres numeros
y muestre cual delos tres es mayor, medio y chico
*/
namespace Hola;
class mayor2
{
    int num1,num2,num3;
    int mayor,menor,medio;
    public  void mensaje(){
        

        Console.WriteLine("Ingrese el numero 1:");
        num1=Convert.ToInt16(Console.ReadLine());
        Console.WriteLine("Ingrese el numero 2:");
        num2=Convert.ToInt16(Console.ReadLine());
        Console.WriteLine("Ingrese el numero 3:");
        num3=Convert.ToInt16(Console.ReadLine());

        if (num1>num2&&num1>num3)
        {
            mayor=num1;
            if(num2>num3)
            {
                medio=num2;
            }else if(num3>num2)
            {
                medio = num3;
            }
            else
            {
                menor =num2;
            }       

        } 
        Console.WriteLine($"el mayo es {mayor}, el medio es {medio} y el menor es {menor}");
    }
}