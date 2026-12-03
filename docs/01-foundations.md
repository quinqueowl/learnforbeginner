pembelajarannya: output, variable, type data and type casting, user input, operator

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
- string
- int
- double
- decimal
- bool

```csharp
string isString = "Hello";
int isInt = 10;
decimal isDecimal = 12.5m;
double isDouble = 129.21;
bool isBool = false;
```

Lalu ada beberapa kemiripan, ini hanya sebagai info pendukung. Jadi sebenarnya tidak ada yang berbeda dari tipe yang telah disebutkan diatas, ini hanya bentuk penulisan nya saja yang berbeda, berikut:
- string => String | System.String
- int => Int32 | System.Int32
- double => Double | System.Double
- decimal => Decimal | System.Decimal
- bool => Boolean | System.Boolean

```csharp
// penulisannya:
String username = "kiywwhu"; 
string passsword = "aahysa12!";
```

jadi hanya bentuk penulisannya saja yang berbeda.

Lalu lanjut ke type casting, type casting adalah mengubah tipe data dari satu tipe ke tipe data lain. Di dalam materi type casting, ada 2 tipe cara ke casting, yaitu: `Convert` dan `Parse`
- Convert
Kalau convert itu, kamu mau ubah apapun data nya, dari data a ke data b, bisa diubah. Contohnya:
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

- Parse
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

## Operator
### Aritmatika Operator
Berikut operator aritmatika yang sering digunakan:
- Penjumlahan: `+`
- Pengurangan: `-`
- Perkalian: `*`
- Pembagian: `/`
- Sisa bagi: `%` (modulus)
- Increment: `++` (menambahkan 1)
- Decrement: `--` (mengurangi 1)

### Assignment Operator

### Comparison Operator
Berikut operator perbandingan yang sering digunakan:
- Sama dengan: `==`
- Tidak sama dengan: `!=`
- Lebih besar dari: `>`
- Lebih kecil dari: `<`
- Lebih besar dari sama dengan: `>=`
- Lebih kecil dari sama dengan: `<=`

### Logical Operator
Berikut operator logika yang sering digunakan:
| Operator  | Nama     |   Artinya                         |
|-----------|----------|-----------------------------------|
| &&        | AND      | true jika kedua operand true      |
| ||        | OR       | true jika salah satu operand true |
| !         | NOT      | true jika operand false           |


Tabel
| A     | B     |   A && B  |   A || B  |
|-------|-------|-----------|-----------|
| true  | true  | true      | true      |
| true  | false | false     | true      |
| false | true  | false     | true      |
| false | false | false     | false     |

