BankTransfer bankTransfer = new BankTransfer();
Ewallet ewallet = new Ewallet();
KartuKredit kartuKredit = new KartuKredit();

Console.WriteLine("---Simulasi ChekOut---");
Console.WriteLine("---Pilih Metode---");
Console.WriteLine("1. Bank Transfer \n2. E-wallet \n3. Kartu Kredit");
Console.Write("Pilihan Anda (1/2/3): ");
string Pilihan = Console.ReadLine();

switch (Pilihan)
{
    case "1":
        bankTransfer.Bayar(10000);
        break;
    case "2":
        ewallet.Bayar(10000);
        break;
    case "3":
        KartuKredit kartuKredit1 = new KartuKredit();
        kartuKredit.Bayar(10000);
        break;
    default:
        Console.WriteLine("Pilihan Invalid");
        break;
}

class MetodePembayaran
{
    public virtual void Bayar(int jumlah)
    {
        Console.WriteLine("Segera lakukan pembayaran sebesar Rp(jumlah)");
    }
}

class BankTransfer : MetodePembayaran
{
    public override void Bayar(int jumlah)
    {
        Console.WriteLine("Silahkan transfer sejumlah(jumlah) ke nomor rekening 74212424");
    }
}

class Ewallet : MetodePembayaran
{
    public override void Bayar(int jumlah)
    {
        Console.WriteLine($"Saldo terpotong sejumlah Rp(jumlah)");
    }
}

class KartuKredit : MetodePembayaran
{
    public override void Bayar(int jumlah)
    {
        Console.WriteLine($"Silahkan transfer sejumlah Rp{jumlah}");
    }
}