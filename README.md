# Radix Sort en C# .NET 10

Proyecto final de **Estructura de Datos** · Ingeniería en Informática · TecNM Campus Monclova
Autora: **Daniela Garcia**

Implementación propia de **Radix Sort** en sus tres variantes —**LSD**, **MSD estable** y **MSD in-place**— con una aplicación de **Windows Forms** que muestra el algoritmo paso a paso y una **aplicación de consola** con verificación y benchmark. No se usa `Array.Sort`, `OrderBy` ni ninguna librería para ordenar: `Array.Sort` aparece solo como referencia en las pruebas.

- Video: [https://youtu.be/4yw_zwBP_AM](https://youtu.be/4yw_zwBP_AM)
- Presentación: [docs/Radix_Sort_presentacion.pdf](docs/Radix_Sort_presentacion.pdf)

## Características

- Tres variantes: LSD (iterativa, estable), MSD estable (recursiva, con buffer) y MSD in-place (recursiva, con intercambios, no estable).
- Orden **ascendente y descendente** con el mismo algoritmo (`DescendingDigitExtractor`).
- Genérico mediante `IDigitExtractor<T>`: **14 tipos**, entre ellos `int`, `double`, `char` y `string`, además de `byte`, `sbyte`, `short`, `ushort`, `uint`, `long`, `ulong`, `float`, `bool` y un tipo propio `CustomItem` (Id:Nombre) para comprobar la estabilidad.
- Enteros negativos: la clave se desplaza por el mínimo de los datos (`ShiftedKeyDigitExtractor`).
- `float` y `double`: la clave se codifica por bits para conservar el orden (`KeyEncoder`).
- Métricas: tiempo, comparaciones (siempre 0), movimientos, lecturas de dígito, pasadas y memoria auxiliar.
- Datos por teclado, generados al azar o importados desde `.txt`, `.csv`, `.json` y `.xml` (ejemplos en `RadixSort/DatosPrueba/`).

## Estructura

```
RadixSort.slnx
RadixSort.Core/   Biblioteca: algoritmos, extractores de dígitos, catálogo de tipos, métricas y trazas
RadixSort.Cli/    Consola: tipos, ordenar, verificar, benchmark, ayuda
RadixSort/        Windows Forms: Paso a paso, Barras, Traza, Resultado y Comparación
```

## Requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Windows para la interfaz gráfica (Visual Studio 2022 o posterior). La consola y la biblioteca también compilan en Linux y macOS.

## Cómo ejecutar

**Windows Forms:** abrir `RadixSort.slnx` en Visual Studio, establecer `RadixSort` como proyecto de inicio y pulsar F5. O bien:

```
dotnet run --project RadixSort
```

**Consola:**

```
dotnet run --project RadixSort.Cli -- ayuda
dotnet run --project RadixSort.Cli -- tipos
dotnet run --project RadixSort.Cli -- ordenar --tipo int --valores "170, 45, 75, 25, 2, 24, 802, 66"
dotnet run --project RadixSort.Cli -- ordenar --tipo string --orden desc --variante msd --valores "pera, manzana, ab, zeta"
dotnet run --project RadixSort.Cli -- ordenar --tipo double --generar 20 --pasos
dotnet run --project RadixSort.Cli -- verificar
dotnet run -c Release --project RadixSort.Cli -- benchmark --tamanos 100,1000,10000,50000,100000 --csv resultados.csv
```

Opciones de `ordenar`: `--tipo`, `--variante lsd|msd|msd-inplace`, `--orden asc|desc`, una fuente (`--valores`, `--archivo` o `--generar N`), y opcionalmente `--pasos`, `--traza archivo.log` y `--guardar archivo`.

### Los cuatro tipos en consola, ascendente y descendente

Comandos y resultados reales (`--orden asc` es el valor por defecto; con `--orden desc` se invierte sin cambiar de algoritmo):

| Tipo | Comando (`dotnet run --project RadixSort.Cli -- ordenar ...`) | Ascendente | Descendente |
|---|---|---|---|
| `int` | `--tipo int --valores "170, 45, -75, 25, 2, 24, 802, 66"` | -75, 2, 24, 25, 45, 66, 170, 802 | 802, 170, 66, 45, 25, 24, 2, -75 |
| `double` | `--tipo double --valores "3.5, -0.25, 12, -7.75, -1000"` | -1000, -7.75, -0.25, 3.5, 12 | 12, 3.5, -0.25, -7.75, -1000 |
| `char` | `--tipo char --valores "r, a, d, i, x"` | 'a', 'd', 'i', 'r', 'x' | 'x', 'r', 'i', 'd', 'a' |
| `string` | `--tipo string --valores "pera, manzana, ab, abc, a, zeta"` | "a", "ab", "abc", "manzana", "pera", "zeta" | "zeta", "pera", "manzana", "abc", "ab", "a" |

Todas usan LSD por defecto; con `--variante msd` o `--variante msd-inplace` se usan las otras dos.

## Capturas de pantalla

| Paso a paso | Barras |
|---|---|
| ![Paso a paso](docs/capturas/paso-a-paso.png) | ![Barras](docs/capturas/barras.png) |

| Resultado | Comparación |
|---|---|
| ![Resultado](docs/capturas/resultado.png) | ![Comparación](docs/capturas/comparacion.png) |

![Benchmark en consola](docs/capturas/benchmark-consola.png)

## Complejidad

| Variante | Mejor (Ω) | Promedio (Θ) | Peor (O) | Espacio | Estable | In-place |
|---|---|---|---|---|---|---|
| LSD | Ω(d·n) | Θ(d·n) | O(d·n) | O(n + k) | Sí | No |
| MSD estable | Ω(n) | Θ(n log₁₀ n) | O(d·n) | O(n + d·k) | Sí | No |
| MSD in-place | Ω(n) | Θ(n log₁₀ n) | O(d·n) | O(d·k) | No | Sí |

n = número de elementos, d = dígitos de la clave mayor, k = base (10 para enteros).

## Resultados del benchmark

`int`, valores de −9 999 a 9 999, mejor de 3 corridas con `Stopwatch` en Release. Tiempos en milisegundos (dependen de la máquina). Los tiempos cambian un poco en cada corrida; lo que se mantiene son los movimientos, intercambios y celdas auxiliares. Datos completos en [`resultados.csv`](resultados.csv).

**Datos aleatorios**

| n | LSD | MSD | MSD in-place | Array.Sort |
|---:|---:|---:|---:|---:|
| 100 | 0.052 | 0.092 | 0.062 | 0.001 |
| 1 000 | 0.34 | 0.71 | 0.78 | 0.025 |
| 10 000 | 1.03 | 4.04 | 4.99 | 0.47 |
| 50 000 | 6.41 | 6.09 | 7.95 | 2.90 |
| 100 000 | 10.27 | 9.21 | 15.26 | 6.04 |

**n = 100 000 por orden de entrada**

| Escenario | LSD | MSD | MSD in-place | Array.Sort |
|---|---:|---:|---:|---:|
| Aleatorio | 10.27 | 9.21 | 15.26 | 6.04 |
| Ordenado | 11.10 | 10.32 | 8.17 | 1.66 |
| Invertido | 9.78 | 8.13 | 9.77 | 1.17 |

**Operaciones con n = 100 000 (aleatorio)**

| | LSD | MSD | MSD in-place |
|---|---:|---:|---:|
| Comparaciones | 0 | 0 | 0 |
| Movimientos / intercambios | 1 000 000 | 1 000 000 | 403 943 |
| Memoria auxiliar (celdas) | 100 010 | 100 100 | 150 |

**Teoría contra práctica**

- LSD crece de forma lineal: de 10 000 a 100 000 elementos (×10) el tiempo pasa de 1.03 a 10.27 ms (≈ ×10).
- LSD hace exactamente 2·d·n movimientos (d = 5: uno al colocar y otro al copiar en cada pasada) y su tiempo casi no cambia con el orden de entrada.
- MSD in-place usa solo 150 celdas auxiliares, a cambio de perder la estabilidad.
- Con `int` hasta 100 000 elementos, `Array.Sort` fue más rápido: la constante de Radix en base 10 (5 pasadas, buffer y copias) pesa más que la diferencia entre Θ(d·n) y Θ(n log n) a este tamaño.

## Referencias

- Cormen, T. H., Leiserson, C. E., Rivest, R. L. y Stein, C. *Introduction to Algorithms*, 4.ª ed., MIT Press, cap. 8 (Lema 8.3).
