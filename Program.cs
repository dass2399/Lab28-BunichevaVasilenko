Console.WriteLine(">>> Поиск и сортировка <<<");
Console.WriteLine();

int count = ReadIntInRange("Количество элементов (0–20): ", 0, 20);
int[] numbers = new int[count];

for (int i = 0; i < numbers.Length; i++)
{
    numbers[i] = ReadIntInRange($"Элемент {i}: ", -100, 100);
}

int target = ReadIntInRange("Какое число найти: ", -100, 100);

int linearOriginal = LinearSearch(numbers, target);

int[] bubbleSorted = CopyArray(numbers);
int[] selectionSorted = CopyArray(numbers);

BubbleSort(bubbleSorted);
SelectionSort(selectionSorted);

int linearSorted = LinearSearch(bubbleSorted, target);
int binarySorted = BinarySearchFirst(bubbleSorted, target);

Console.WriteLine();
Console.WriteLine($"Исходный массив: [{string.Join(" ", numbers)}]");
Console.WriteLine($"Пузырьковая сортировка: [{string.Join(" ", bubbleSorted)}]");
Console.WriteLine($"Сортировка выбором: [{string.Join(" ", selectionSorted)}]");
Console.WriteLine($"Исходный массив после сортировок: [{string.Join(" ", numbers)}]");
Console.WriteLine();

PrintSearchResult("Линейный поиск в исходном массиве", linearOriginal);
PrintSearchResult("Линейный поиск в отсортированном массиве", linearSorted);
PrintSearchResult("Двоичный поиск в отсортированном массиве", binarySorted);


int ReadIntInRange(string prompt, int min, int max)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();

        if (int.TryParse(input, out int value) && value >= min && value <= max)
        {
            return value;
        }

        Console.WriteLine($"Введите целое число от {min} до {max}");
    }
}

int[] CopyArray(int[] source)
{
    int[] copy = new int[source.Length];
    for (int i = 0; i < source.Length; i++)
    {
        copy[i] = source[i];
    }
    return copy;
}

int LinearSearch(int[] array, int target)
{
    for (int i = 0; i < array.Length; i++)
    {
        if (array[i] == target)
        {
            return i;
        }
    }
    return -1;
}

int BinarySearchFirst(int[] array, int target)
{
    int left = 0;
    int right = array.Length - 1;
    int result = -1;

    while (left <= right)
    {
        int middle = left + (right - left) / 2;

        if (array[middle] == target)
        {
            result = middle;
            right = middle - 1;
        }
        else if (array[middle] < target)
        {
            left = middle + 1;
        }
        else
        {
            right = middle - 1;
        }
    }
    return result;
}

void BubbleSort(int[] array)
{
    for (int pass = 0; pass < array.Length - 1; pass++)
    {
        bool swapped = false;

        for (int i = 0; i < array.Length - 1 - pass; i++)
        {
            if (array[i] > array[i + 1])
            {
                int temp = array[i];
                array[i] = array[i + 1];
                array[i + 1] = temp;
                swapped = true;
            }
        }

        if (!swapped) break;
    }
}

void SelectionSort(int[] array)
{
    for (int i = 0; i < array.Length - 1; i++)
    {
        int minIndex = i;
        for (int j = i + 1; j < array.Length; j++)
        {
            if (array[j] < array[minIndex])
            {
                minIndex = j;
            }
        }
        if (minIndex != i)
        {
            int temp = array[i];
            array[i] = array[minIndex];
            array[minIndex] = temp;
        }
    }
}

void PrintSearchResult(string title, int index)
{
    if (index == -1)
    {
        Console.WriteLine($"{title}: значение не найдено");
    }
    else
    {
        Console.WriteLine($"{title}: первый индекс {index}");
    }
}

//самостоятельное задание вариант 2

Console.WriteLine();
Console.WriteLine("Сравнение числа проверок поиска");

int[] sortedForCompare = CopyArray(numbers);
BubbleSort(sortedForCompare);

int linearIdx = LinearSearchWithChecks(sortedForCompare, target, out int linearChecks);
int binaryIdx = BinarySearchFirstWithChecks(sortedForCompare, target, out int binaryChecks);

Console.WriteLine($"Отсортированный массив: [{string.Join(" ", sortedForCompare)}]");
Console.WriteLine($"Линейный поиск: индекс {linearIdx}, проверено позиций: {linearChecks}");
Console.WriteLine($"Двоичный поиск: индекс {binaryIdx}, проверено позиций: {binaryChecks}");

int LinearSearchWithChecks(int[] array, int target, out int checks)
{
    checks = 0;
    for (int i = 0; i < array.Length; i++)
    {
        checks++;
        if (array[i] == target)
        {
            return i;
        }
    }
    return -1;
}

int BinarySearchFirstWithChecks(int[] array, int target, out int checks)
{
    checks = 0;
    int left = 0;
    int right = array.Length - 1;
    int result = -1;

    while (left <= right)
    {
        checks++;
        int middle = left + (right - left) / 2;

        if (array[middle] == target)
        {
            result = middle;
            right = middle - 1;
        }
        else if (array[middle] < target)
        {
            left = middle + 1;
        }
        else
        {
            right = middle - 1;
        }
    }
    return result;
}