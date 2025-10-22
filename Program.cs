class Mahasiswa
{
    string nim;
    string nama;
    string jenisKelamin;
    string kelas;
    string angkatan;
    public Dictionary<string, Dictionary<string, string>> nilaiSemester;

    public Mahasiswa (string nim, string nama, string jenisKelamin, string kelas, string angkatan)
    {
        this.nim = nim;
        this.nama = nama;
        this.jenisKelamin = jenisKelamin;
        this.kelas = kelas;
        this.angkatan = angkatan;
        nilaiSemester = new Dictionary<string, Dictionary<string, string>>();
    }

    public string Nim
    {
        get { return this.nim; }
        set { this.nim = value; }
    }
    public string Nama
    {
        get { return this.nama; }
        set { this.nama = value; }
    }
    public string JenisKelamin
    {
        get { return this.jenisKelamin; }
        set { this.jenisKelamin = value; }
    }
    public string Kelas
    {
        get { return this.kelas; }
        set { this.kelas = value; }
    }
    public string Angkatan
    {
        get { return this.angkatan; }
        set { this.angkatan = value; }
    }

    public void ngerjainLaprak()
    {
        Console.WriteLine($"{this.nama} lagi ngerjain laprak");
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        Mahasiswa fathin = new Mahasiswa("102042330120", "Fathin Abrar Athaullah", "Laki-Laki", "S1SI-KJ-23-003", "2023");
        Mahasiswa ifandy = new Mahasiswa("1020XXXXXXX", "Muhammad Ifandy", "Laki-Laki", "S1SI-KJ-23-003", "2023");
        fathin.nilaiSemester.Add("Semester 1", new Dictionary<string, string>());
        fathin.nilaiSemester["Semester 1"].Add("Alpro", "90");
        Dictionary<string, string> fathinSemester1 = fathin.nilaiSemester["Semester 1"];
        Console.WriteLine(fathinSemester1["Alpro"]);
        // foreach (KeyValuePair<string, Dictionary<string, string>> pair in fathin.nilaiSemester)
        // {
        //     Console.WriteLine($"Key: {pair.Key}, Value: {pair.Value}");
        // }
        // Mahasiswa.ngerjainLaprak(fathin);
        // Mahasiswa.ngerjainLaprak(ifandy);
    }
}