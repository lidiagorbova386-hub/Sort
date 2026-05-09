int[] randomArray = GenerateRandomArray(3, 0, 1); 
int[] arrayCopy = randomArray.ToArray();
Console.WriteLine("Исходный массив:");
Log(randomArray); 
(int compCount1, int swapCount1) = BubbleSort.Sort(randomArray); 
Console.WriteLine("Отсортированный с помощью сортировки пузырьком:");
Log(randomArray); 
(int compCount2, int swapCount2) = InsertionSort.Sort(arrayCopy); 
Console.WriteLine("Отсортированный с помощью сортировки вставками:");
Log(arrayCopy); 
Console.WriteLine($"Сортировка пузырьком[Количество сравнений: {compCount1}, Количество перестановок: {swapCount1}]");
Console.WriteLine($"Сортировка вставками[Количество сравнений: {compCount2}, Количество перестановок: {swapCount2}]");

int[] GenerateRandomArray( int size, int min, int max)
{
    Random random = new Random();
    int[] array = new int[size];
    for (int i=0; i < array.Length; i++)
    {
        array[i] = random.Next(min,max); 
    }
    return array;
}

void Log(int[] array)

    {
        string result= "";
        for (int i =0; i < array.Length; i++)
        {
          result += array[i] +" ";
        }
        System.Console.WriteLine(result);
    }
