pembelajarannya: pow, sqrt, round, ceiling, floor, min, max, abs, pi, truncate

# Math Class

Berikut list method yang akan kita pelajari:

| Method							| Fungsi										| Hasil						|						|
|-----------------------------------|-----------------------------------------------|---------------------------|-----------------------|
| Math.Pow(x, y)					| Pangkat										| Double					| `9`					|
| Math.Sqrt(x)						| Akar kuadrat									| Double					| `5`					|
| Math.Round(x) / Math.Round(x, n)	| Pembulatan (diatas `.5`) Adapun hal tertentu	| Double atau Decimal		|						|
| Math.Ceiling(x)					| Pembulatan keatas								| Double atau Decimal		| `3` (lihat catatan)	|
| Math.Floor(x)						| Pembulatan kebawah							| Double atau Decimal		| `1`					|
| Math.Min(a, b) / Math.Max(a, b)	| Terkecil dan terbesar							| Sama dengan tipe inputnya	|						|
| Math.Abs(x)						| Nilai absolut (menghilangkan minus)			| Sama dengan tipe inputnya	|						|
| Math.PI							| Nilai pi yang akurat							| Double					|						|
| Math.Truncate						| Membuang desimal tanpa membulatkan			| Double atau Decimal		|						|

## Math.Pow
```csharp
// 1. Math.Pow 
// a = bilangan dasar 
// n = bilangan eksponen/pangkatnya 

int a = 5;
int n = 4;

Console.WriteLine($"Hasil 5 pangkat 4: {Math.Pow(a,n)}");

int a2 = 9;
double n2 = 0.5;

Console.WriteLine($"Hasil {a2} pangkat {n2}: {Math.Pow(a2,n2)}");

// ==== > hasilnya selalu double, maka kalau ingin buat variable harus dinyatakan dengan double atau kalau tidak di convert dulu
```

## Math.Sqrt()
```cscharp
// 2. Math.Sqrt()

int akar = 10;

Console.WriteLine($"Akar kuadrat dari {akar}: {Math.Sqrt(akar)}");

int akar2 = 9;

Console.WriteLine($"Akar kuadrat dari {akar2}: {Math.Sqrt(akar2)}");
```

## Math.Round()
```csharp
// 3. Math.Round()
// jika sama atau lebih dari .5, maka akan dibulatkan keatas

double angka1 = 23.2;
double angka2 = 1.9;
double angka3 = 0.5;

Console.WriteLine($"Pembulatan {angka1}: {Math.Round(angka1)}\n Pembulatan {angka2}: {Math.Round(angka2)}\n Pembulatan {angka3}: {Math.Round(angka3)}");

// PENTING: Jika koma pas .5, maka akan digenapkan, berikut contohnya:

double angka4 = 4.4;
double angka5 = 5.5;

Console.WriteLine($"Pembulatan {angka4}: {Math.Round(angka4)}\n Pembulatan {angka5}: {Math.Round(angka5)}");
```

## Math.Ceiling()
```csharp
// 4. Math.Ceiling() 
// Selalu kebawah 

double ceil1 = 3.1;
double ceil2 = 3.9;
double ceil3 = -3.1;

Console.WriteLine($"Pembulatan Ceil {ceil1}: {Math.Ceiling(ceil1)}\nPembulatan Ceil {ceil2}: {Math.Ceiling(ceil2)}\nPembulatan Ceil {ceil3}: {Math.Ceiling(ceil3)}");
```

## Math.Floor()
```csharp
 // 5. Math.Floor()
// Selalu keatas

double floor1 = 5.1;
double floor2 = 5.9;
double floor3 = -5.1;

Console.WriteLine($"Pembulatan Floor {floor1}: {Math.Ceiling(floor1)}\nPembulatan Floor {floor2}: {Math.Ceiling(floor2)}\nPembulatan Floor {floor3}: {Math.Ceiling(floor3)}");
```

## Math.Max() &  Math.Min()
```csharp
// 6. Math.Max() & Math.Min()
Console.WriteLine(Math.Min(3, 4));
Console.WriteLine(Math.Max(3, 4));
```

## Math.Abs
```csharp
// 7. Math.Abs()

Console.WriteLine(Math.Abs(-7));     // 7
Console.WriteLine(Math.Abs(-3.5));   // 3.5
Console.WriteLine(Math.Abs(5));      // 5
```