public class Fracao
{
    public int Numerador;
    public int Denominador;

    // dois numeros
    public Fracao(int numerador, int denominador)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(denominador);
        Numerador = numerador;
        Denominador = denominador;
        Simplificar(); //usei função pq ficou muito repetitivo
    }

    //numero sozinho
    public Fracao(int numerador)
    {
        Numerador = numerador;
        Denominador = 1;
    }

    // escrito
    public Fracao(string texto)
    {
        string[] partes = texto.Split('/');
        Numerador = int.Parse(partes[0]);
        Denominador = int.Parse(partes[1]);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(Denominador);
        Simplificar();
    }

    // decimal
    public Fracao(double numero)
    {
        Denominador = 1;
        while (numero != (int)numero)
        {
            numero *= 10;
            Denominador *= 10;
        }
        Numerador = (int)numero;
        Simplificar();
    }

    // mdc (peguei do ultimo trabalho)
    private static int CalcularMDC(int a, int b)
    {
        a = Math.Abs(a);
        b = Math.Abs(b);

        while (b != 0)
        {
            int resto = a % b;
            a = b;
            b = resto;
        }
        return a;
    }

    //simplicação, divide pelo mdc
    private void Simplificar()
    {
        int mdc = CalcularMDC(Numerador, Denominador);
        Numerador /= mdc;
        Denominador /= mdc;
    }


    // somas

    //numero inteiro
    public Fracao Somar(int numero)
    {
        int novoNumerador = Numerador + (numero * Denominador);
        return new Fracao(novoNumerador, Denominador);
    }

    // fraçao com fraçao
    public static Fracao operator +(Fracao f1, Fracao f2)
    {
        int novoNumerador = (f1.Numerador * f2.Denominador) + (f2.Numerador * f1.Denominador);
        int novoDenominador = f1.Denominador * f2.Denominador;
        return new Fracao(novoNumerador, novoDenominador);
    }

    // op + int
    public static Fracao operator +(Fracao f, int numero)
    {
        return f + new Fracao(numero);
    }

    // op + decimal
    public static Fracao operator +(Fracao f, double numero)
    {
        return f + new Fracao(numero);
    }

    // op + fraçao string
    public static Fracao operator +(Fracao f, string texto)
    {
        return f + new Fracao(texto);
    }

    // op == iguais
    public static bool operator ==(Fracao f1, Fracao f2)
    {
        //if (f1 is null && f2 is null) return true;
        //if (f1 is null || f2 is null) return false;

        return f1.Numerador == f2.Numerador && f1.Denominador == f2.Denominador;
    }

    // op != diferentes
    public static bool operator !=(Fracao f1, Fracao f2)
    {
        return !(f1 == f2);
    }

    // op < menor
    public static bool operator <(Fracao f1, Fracao f2)
    {
        return (f1.Numerador * f2.Denominador) < (f2.Numerador * f1.Denominador);
    }

    // op maior
    public static bool operator >(Fracao f1, Fracao f2)
    {
        return f2 < f1;
    }

    // op <= menor ou igual
    public static bool operator <=(Fracao f1, Fracao f2)
    {
        return f1 < f2 || f1 == f2;
    }

    // op >= maior ou igual
    public static bool operator >=(Fracao f1, Fracao f2)
    {
        return f1 > f2 || f1 == f2;
    }

    // classificações q o marcio pediu

    // propria, num menor q den
    public bool IsPropria
    {
        get { return Math.Abs(Numerador) < Denominador; }
    }

    // impropria, num maior q den
    public bool IsImpropria
    {
        get { return Math.Abs(Numerador) > Denominador; }
    }

    // aparente, num div pelo den
    public bool IsAparente
    {
        get { return Numerador % Denominador == 0; }
    }

    // unitaria, num é 1
    public bool IsUnitaria
    {
        get { return Math.Abs(Numerador) == 1; }
    }



    //vscode qiuck fix
    public override bool Equals(object obj)
    {
        if (obj is Fracao outra)
            return Numerador == outra.Numerador && Denominador == outra.Denominador;
        return false;
    }

    public override int GetHashCode()
    {
        throw new NotImplementedException();
    }

    // precisar user override se n ele só chama o nome da classe
    public override string ToString()
    {
        return $"{Numerador}/{Denominador}";
    }
}