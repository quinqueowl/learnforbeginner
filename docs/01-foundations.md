# Foundations

Pembelajarannya: output, variable, type data and type casting, user input, operator

## Output & Variable 
```csharp
static void Main(string[] args)
{
    // output
    Console.WriteLine("Hello, world!"); // setelah di cetak, langsung pindah ke baris baru
    Console.Write("Hai"); // tetap di baris yang sama

    // variable
    string name = "Wahyu aja";
    int older = 18;
    const string hobby = "Coding"; // const tidak dpt diubah nilai nya
    const double funds = 10450201.00;

    // menampilkannya di terminal 
    Console.WriteLine("nama saya: " + name);
    Console.WriteLine("umur saya: " + older);
    Console.WriteLine("hobby saya: " + hobby);
    Console.WriteLine("dana saya: " + funds);
}
```
Penamaan variable memakai camelCase, contohnya: "sayaWahyu", lalu variable tidak boleh diawali dengan angka

## Type Data & Type Casting 
Tipe yang paling sering dipakai di aplikasi CRUD:

| Tipe      | Fungsi                         | Contoh nilai    |
|-----------|--------------------------------|-----------------|
| `string`  | teks                           | `"Hello"`       |
| `int`     | bilangan bulat                 | `10`            |
| `double`  | bilangan desimal umum          | `129.21`        |
| `decimal` | uang / harga (akhiran `m`)     | `12.5m`         |
| `bool`    | benar atau salah               | `true`, `false` |

```csharp
string isString = "Hello";
int isInt = 10;
decimal isDecimal = 12.5m;
double isDouble = 129.21;
bool isBool = false;
```

Lalu ada beberapa kemiripan, ini hanya sebagai info pendukung. Jadi sebenarnya tidak ada yang berbeda dari tipe yang telah disebutkan diatas, ini hanya bentuk penulisan nya saja yang berbeda, berikut:

| Keyword C# | Class .NET | Nama lengkap     |
|------------|------------|------------------|
| `string`   | `String`   | `System.String`  |
| `int`      | `Int32`    | `System.Int32`   |
| `double`   | `Double`   | `System.Double`  |
| `decimal`  | `Decimal`  | `System.Decimal` |
| `bool`     | `Boolean`  | `System.Boolean` |

```csharp
// penulisannya:
String username = "kiywwhu"; 
string password = "aahysa12!";
```

jadi hanya bentuk penulisannya saja yang berbeda.

Lalu lanjut ke type casting, type casting adalah mengubah tipe data dari satu tipe ke tipe data lain. Di dalam materi type casting, ada 2 tipe cara ke casting, yaitu: `Convert` dan `Parse`

### Convert
Kalau convert itu, data yang mau diubah bisa dari berbagai tipe (string, int, double, bool, dll), dari data a ke data b. Tapi nilainya tetap harus masuk akal, kalau tidak bakal error (contoh: `Convert.ToInt32("abc")` akan error). Contohnya:
```csharp
 // type casting 
string isString = "Hello";
int isInt = 10;
decimal isDecimal = 12.5m;
double isDouble = 129.21;
bool isBool = false;

// with Convert 
string isIntToString = Convert.ToString(isInt); // convert int to string <-> bisa sebaliknya 
Console.WriteLine($"isIntToString: {isIntToString} - type: {isIntToString.GetType()}"); // ini namanya String Interpolation dan GetType() untuk mengetahui tipe data dari variable

bool isDecimalToBool = Convert.ToBoolean(isDecimal);
Console.WriteLine($"isDecimalToBool: {isDecimalToBool} - type: {isDecimalToBool.GetType()}");

int isBoolToInt = Convert.ToInt32(isBool);
Console.WriteLine($"isBoolToInt: {isBoolToInt} - type: {isBoolToInt.GetType()}");

int isDoubleToInt = Convert.ToInt32(isDouble);
Console.WriteLine($"isDoubleToInt: {isDoubleToInt} - type: {isDoubleToInt.GetType()}");
```

Hasil dari contoh di atas:

| Kode                         | Hasil    | Keterangan                                      |
|------------------------------|----------|-------------------------------------------------|
| `Convert.ToString(10)`       | `"10"`   | angka jadi teks                                 |
| `Convert.ToBoolean(12.5m)`   | `true`   | angka selain 0 dianggap `true`                  |
| `Convert.ToInt32(false)`     | `0`      | `false` jadi 0, `true` jadi 1                   |
| `Convert.ToInt32(129.21)`    | `129`    | desimal dibulatkan ke bilangan bulat terdekat   |

### Parse
Kalau parse itu, kamu mengubah tipe `String to any data`, jadi tipe yang kamu ubah itu harus dari tipe string. Contohnya:
```csharp
// with Parse
int umur = int.Parse("20");
Console.WriteLine($"string to int: {umur} - type: {umur.GetType()}");

double tinggi = double.Parse("170.5");
Console.WriteLine($"string to double: {tinggi} - type: {tinggi.GetType()}");

decimal harga = decimal.Parse("19.99");
Console.WriteLine($"string to decimal: {harga} - type: {harga.GetType()}");

bool aktif = bool.Parse("true");
Console.WriteLine($"string to bool: {aktif} - type: {aktif.GetType()}");
```


### Perbandingan Convert dan Parse

|                    | Convert                       | Parse                    |
|--------------------|-------------------------------|--------------------------|
| Data asal          | berbagai tipe                 | hanya `string`           |
| Contoh             | `Convert.ToInt32(129.21)`     | `int.Parse("20")`        |
| Isi tidak valid    | error                         | error                    |
| Input `null`       | hasilnya `0` (untuk angka)    | error                    |

Jadi seperti itu, cukup mudah harusnya.

## User Input
```csharp
// user input
Console.Write("Enter your name: ");
string name = Console.ReadLine();
Console.WriteLine("Halo, " + name);
```

`Console.ReadLine()` selalu menghasilkan string. Walaupun mengetikkan angka, maka wajib convert:
```csharp
Console.Write("Umur kamu: ");
int umur = int.Parse(Console.ReadLine());
Console.WriteLine("Umur kamu 1 tahun kemudian: " + (umur + 1));
```

Kalau tidak di convert, `"10" + "20"` hasilnya `"1020"` bukan `30`, karena `+` pada string itu menyambung teks.

## Operator
### Arithmetic Operator
Berikut operator aritmetika yang sering digunakan:

| Operator | Nama                    | Contoh   | Hasil                |
|----------|-------------------------|----------|----------------------|
| `+`      | Penjumlahan             | `7 + 2`  | `9`                  |
| `-`      | Pengurangan             | `7 - 2`  | `5`                  |
| `*`      | Perkalian               | `7 * 2`  | `14`                 |
| `/`      | Pembagian               | `7 / 2`  | `3` (lihat catatan)  |
| `%`      | Sisa bagi (modulus)     | `7 % 2`  | `1`                  |
| `++`     | Increment (tambah 1)    | `x++`    | `x` naik 1           |
| `--`     | Decrement (kurang 1)    | `x--`    | `x` turun 1          |

berikut pengaplikasiannya:
```csharp
 // Aritmatika operator
int a = 10;
int b = 5;

int add = a + b;
Console.WriteLine($"Add: {a} + {b} = {add}");

int sub = a - b;
Console.WriteLine($"Sub: {a} - {b} = {sub}");

int mult = a * b;
Console.WriteLine($"Mult: {a} * {b} = {mult}");

int div = a / b;
Console.WriteLine($"Div: {a} / {b} = {div}");

int mod = a % b;
Console.WriteLine($"Mod: {a} % {b} = {mod}");
```

Untuk increment dan decrement, ada 2 cara penulisan: `prefix` dan `postfix`. Contohnya:
- `prefix`: nilainya dari variable langsung diubah, baru kemudian diambil nilainya.
```csharp
int incPre = ++b;
Console.WriteLine($"Inc prefix: {incPre}");
int decPre = --a;
Console.WriteLine($"Dec prefix: {decPre}");
```  

- 'postfix': nilai nya menggunakan nilai variable saat ini dulu, baru setelah itu diubah nilainya.
```csharp
int incPost = a++;
Console.WriteLine($"Inc postfix: {incPost}++ = {a}");
int decPost = b--;
Console.WriteLine($"Dec postfix: {decPost}-- = {b}");
```       


### Assignment Operator
Assignment itu memasukkan nilai ke variable. Tanda `=` di sini artinya "isi variable di kiri dengan nilai di kanan", bukan "sama dengan" seperti di matematika.

| Operator | Sama dengan     | Contoh (`x` awalnya 10) | Hasil `x` |
|----------|-----------------|-------------------------|-----------|
| `=`      | isi nilai       | `x = 5`                 | `5`       |
| `+=`     | `x = x + n`     | `x += 5`                | `15`      |
| `-=`     | `x = x - n`     | `x -= 3`                | `7`       |
| `*=`     | `x = x * n`     | `x *= 2`                | `20`      |
| `/=`     | `x = x / n`     | `x /= 2`                | `5`       |
| `%=`     | `x = x % n`     | `x %= 3`                | `1`       |

Berikut pengaplikasiannya:

```csharp
// Assignment operator
int a = 10;

Console.WriteLine($"Add: {a += 10}"); // sama seperti a = a + 10
Console.WriteLine($"Sub: {a -= 10}"); // sama seperti a = a - 10
Console.WriteLine($"Mult: {a *= 10}"); // sama seperti a = a * 10
Console.WriteLine($"Div: {a /= 10}"); // sama seperti a = a / 10
Console.WriteLine($"Mod: {a %= 10}"); // sama seperti a = a % 10
```

### Comparison Operator
Berikut operator perbandingan yang sering digunakan. Hasilnya selalu `true` atau `false`.

| Operator | Artinya                       | Contoh (`a = 10`, `b = 3`) | Hasil   |
|----------|-------------------------------|----------------------------|---------|
| `==`     | Sama dengan                   | `a == b`                   | `false` |
| `!=`     | Tidak sama dengan             | `a != b`                   | `true`  |
| `>`      | Lebih besar dari              | `a > b`                    | `true`  |
| `<`      | Lebih kecil dari              | `a < b`                    | `false` |
| `>=`     | Lebih besar dari sama dengan  | `a >= 10`                  | `true`  |
| `<=`     | Lebih kecil dari sama dengan  | `a <= 3`                   | `false` |

Pengaplikasian equal to / not equal to:
```csharp
// equal to / not equal to

Console.WriteLine($"Equal to : {10 == 10}");
Console.WriteLine($"Not equal to : {10 != 20}");
```


Pengaplikasian less/greater than:
```csharp
// less/less than and greater/greater than

int umur = 18;                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      
bool remaja = umur >= 15;
Console.WriteLine($"Check remaja: {remaja}" );

int uang = 20000;
bool jajan = uang > 130000;
Console.WriteLine($"Check apakah cukup?: {jajan}");
```

Jangan tertukar: `=` itu mengisi nilai, sedangkan `==` itu membandingkan nilai.

### Logical Operator
Berikut operator logika yang sering digunakan:

| Operator   | Nama | Artinya                                        |
|------------|------|------------------------------------------------|
| `&&`       | AND  | `true` jika kedua operand `true`               |
| `\|\|`     | OR   | `true` jika salah satu operand `true`          |
| `!`        | NOT  | membalik nilai (`true` jadi `false`, begitu juga sebaliknya) |

Tabel kebenaran:

| A     | B     | `A && B` | `A \|\| B` |
|-------|-------|----------|------------|
| true  | true  | true     | true       |
| true  | false | false    | true       |
| false | true  | false    | true       |
| false | false | false    | false      |

Berikut contoh penerapannya:
```csharp
int umur = 20;
bool punyaKTP = true;

// AND: dua syarat harus terpenuhi jika ingin true
bool bolehMasuk = umur >= 17 && punyaKTP;
Console.WriteLine($"Hasil: {bolehMasuk}");

// OR: salah satu syarat true, maka output akhir nya true
bool diskon = umur < 10 || umur > 50;
Console.WriteLine($"Hail: {diskon}");

// NOT: membalik nilai 
bool belumDewasa = !(umur >= 10);
Console.WriteLine($"Belum dewasa: {belumDewasa}");
```

-------------------------------------------------------------------------------------------------------------------------

## Latihan 
- **Latihan 1: Biodata**. Minta pengguna mengisi `nama`, `umur (int)`, dan `tinggi (double)`, lalu tampilkan dengan rapi menggunakan `\t`.
- **Latihan 2: Kalkulator**. Kembangkan contoh di atas. Coba dua kali, pertama dengan variabel `int`, kedua dengan `double`. Bandingkan hasil pembagiannya dan jelaskan sendiri alasannya.
- **Latihan 3: Konversi suhu**. Ubah Celsius ke Fahrenheit dengan rumus `F = C * 9 / 5 + 32`. Cobalah dengan `int` lalu `double`, dan amati perbedaannya.
- **Latihan 4: Konversi waktu**. Pengguna memasukkan jumlah detik (misalnya 3725). Tampilkan dalam format `1 jam 2 menit 5 detik` memakai `/` dan `%`.
- **Latihan 5: Tebak hasilnya**. Tebak sebelum menjalankan kodenya, lalu cocokkan:
```csharp
Console.WriteLine(7 / 2);
Console.WriteLine(7 % 2);
Console.WriteLine(7 / 2.0);
Console.WriteLine((int)3.99);
Console.WriteLine(2 + 3 * 4);

int x = 5;
x += 3;
x++;
Console.WriteLine(x);
```

tes