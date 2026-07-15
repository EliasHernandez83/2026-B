
#include <stdio.h>
int main()
{
    int num1,num2,num3;
    int mayor,medio,menor;

    printf("Ingrese el numero: ");
    scanf("%d",&num1);
    printf("Ingrese el numero: ");
    scanf("%d",&num2);
    printf("Ingrese el numero: ");
    scanf("%d",&num3);

    if(num1>num2 && num1>num3)
    {
        mayor=num1;
        if(num2>num3)
        {
            medio=num2;
            menor=num3;
        }
        else{
            medio=num3;
            menor=num2;
        }       
    }else if(num2>num1 && num2>num3)
    {
        mayor=num2;
        if(num1>num3)
        {
            medio=num1;
            menor=num3;
        }
        else{
            medio=num3;
            menor=num1;
        }
    }
    else{
        mayor=num3;
        if(num1>num2)
        {
            medio=num1;
            menor=num2;
        }else{
            medio=num2;
            menor=num1;
        }
    }

    printf("%d, %d, %d",mayor,medio,menor);
    return 0;
}