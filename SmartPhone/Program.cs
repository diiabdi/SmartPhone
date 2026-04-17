ISmartPhone HpBudi = new Iphone();

Forografer fotografer = new Forografer();
fotografer.Kerja(HpBudi);

HpBudi = new samsung();
fotografer.Kerja(HpBudi);

interface ISmartPhone
{
    public void AmbilFoto();
}

class Iphone : ISmartPhone
{
    public void AmbilFoto()
    {
        Console.WriteLine("Mengaktifkan Sensor kamera Premium ........ Cekrek");
    }
}

class samsung : ISmartPhone
{
    public void AmbilFoto()
    {
        Console.WriteLine("Mengaktifkan Fitur Beauty ........ Cekrek");
    }
}
class Forografer
{
    public void Kerja(ISmartPhone Hp)
    {
        Hp.AmbilFoto();
    }
}