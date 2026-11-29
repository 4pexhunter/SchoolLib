string [] NamaHari = { "Senin", "Selasa", "Rabu", "Kamis", "Jumat", "Sabtu", "Minggu" }; 
int [] jumlahPengunjung = new int [7];
//input jumah pnegungjung
for (int i = 0; i < 7; i++)
{
    Console.Write("Masukkan jumlah pengunjung pada hari " + NamaHari[i] + ": ");
    jumlahPengunjung[i] = int.Parse(Console.ReadLine());
    while (jumlahPengunjung[i] < 0 || jumlahPengunjung[i] > 100)
    {                                                                                                          
        Console.WriteLine("woy jumlah pengunjung harus antara 0 dan 100!");
        Console.Write("Masukkan jumlah pengunjung pada hari " + NamaHari[i] + ": ");
        jumlahPengunjung[i] = int.Parse(Console.ReadLine());
    }
}

//perlihatkan data(otput)
Console.WriteLine("====================================");
Console.WriteLine("MONITORING PERPUSTAKAAN SEKOLAH     ");
Console.WriteLine("====================================");


for (int i = 0; i < NamaHari.Length; i++)
{ 
    string kategori;
    if (jumlahPengunjung[i] < 19)
    {
        kategori = "sepi";
    }
    else if (jumlahPengunjung[i] >= 20 && jumlahPengunjung[i] <= 39)
    {
        kategori = "sedang";
    }
    else
    {
        kategori = "ramai";
    }
    Console.WriteLine(NamaHari[i] + ":  " + jumlahPengunjung[i] + " - " + kategori);


}
    Console.WriteLine("Data berhasil disimpan!");

//menu
System.Console.WriteLine("====================================");
System.Console.WriteLine("       MENU LAPORAN PERPUSTAKAAN    ");
System.Console.WriteLine("====================================");
System.Console.WriteLine("1. Lihat Data Pengunjung");
System.Console.WriteLine("2. Lihat Statistik Kunjungan");
System.Console.WriteLine("3. Lihat Kategori Kunjungan");
System.Console.WriteLine("4. Lihat Rekap Mingguan"); 
System.Console.WriteLine("0. Keluar");
System.Console.WriteLine("====================================");
int pilihan;

do 
{ 
    Console.Write("Pilih menu ");
    pilihan = int.Parse(Console.ReadLine());

    switch (pilihan) 
    { 
        case 1: 
            Console.WriteLine("====================================");
            Console.WriteLine("     DATA PENGUNJUNG PERPUSTAKAAN   ");
            Console.WriteLine("====================================");
            for (int i = 0; i < NamaHari.Length; i++) 
            { 
                Console.WriteLine(NamaHari[i] + ": " + jumlahPengunjung[i]); 
            } 
            break; 
        case 2: 
            int totalPengunjung = 0;
            int jumlahTerbanyak = jumlahPengunjung[0];
            string hariTeramai = NamaHari[0];
            int jumlahTersedikit = jumlahPengunjung[0];
            string hariTersepi = NamaHari[0];
            Console.WriteLine("====================================");
            Console.WriteLine("     STATISTIK KUNJUNGAN            ");
            Console.WriteLine("====================================");
            for (int i = 0; i < NamaHari.Length; i++)
            {
                totalPengunjung += jumlahPengunjung[i];

                if (jumlahPengunjung[i] > jumlahTerbanyak)
                {
                    jumlahTerbanyak = jumlahPengunjung[i];
                    hariTeramai = NamaHari[i];
                }

                if (jumlahPengunjung[i] < jumlahTersedikit)
                {
                    jumlahTersedikit = jumlahPengunjung[i];
                    hariTersepi = NamaHari[i];
                }
            }
            //ratarata
            double rataRata = (double)totalPengunjung / 7;
            Console.WriteLine("Total Pengunjung     : "+totalPengunjung);
            Console.WriteLine("Rata-rata Pengunjung : "+rataRata);
            Console.WriteLine("Hari Teramai         : "+hariTeramai);
            Console.WriteLine("Jumlah Terbanyak     : "+jumlahTerbanyak);
            Console.WriteLine("Hari Tersepi         : "+hariTersepi);
            Console.WriteLine("Jumlah Tersedikit    : "+jumlahTersedikit);
            break; 
        case 3: 
            Console.WriteLine("====================================");
            Console.WriteLine("     KATEGORI KUNJUNGAN PERPUSTAKAAN   ");
            Console.WriteLine("====================================");
            
            for (int i = 0; i < NamaHari.Length; i++)
            {
                string kategori;
                
                if (jumlahPengunjung[i] < 19)
                {
                    kategori = "Sepi";
                }
                else if (jumlahPengunjung[i] <= 39)
                {
                    kategori = "Sedang";
                }
                else
                {
                    kategori = "Ramai";
                }

                Console.WriteLine(NamaHari[i] +": " +jumlahPengunjung[i] +" - " +kategori);
            }
            break;

        case 4: 
             Console.WriteLine("====================================");
            Console.WriteLine("          REKAP MINGGUAN");
            Console.WriteLine("====================================");

            int totalRekap = 0;
            int hariSepi = 0;
            int hariSedang = 0;
            int hariRamai = 0;

            for (int i = 0; i < NamaHari.Length; i++)
            {
                // Akumulator total pengunjung
                totalRekap += jumlahPengunjung[i]; //+= ditambahkan ke yang sudah ad seng wis enk wis pokoe ngunu mumet au ngebag tros

                // Percabangan
                if (jumlahPengunjung[i] < 19)
                {
                    hariSepi++;
                }
                else if (jumlahPengunjung[i] <= 39)
                {
                    hariSedang++;
                }
                else
                {
                    hariRamai++;
                }
            }

            Console.WriteLine("Total Pengunjung : "+totalRekap);
            Console.WriteLine("Hari Sepi        : "+hariSepi);
            Console.WriteLine("Hari Sedang      : "+hariSedang);
            Console.WriteLine("Hari Ramai       : "+hariRamai);
            break; 
        case 0: 
            Console.WriteLine("makasih"); 
            break; 
        default: 
            Console.WriteLine("gak valid woilah / Menu Tidak Tersedia"); 
            break; 
    } 
} while (pilihan != 0);
//oke gas oke gas torang dua korang gas
//bagian optional g dulu