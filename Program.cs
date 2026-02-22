

var array = new SwabBackArray<int>(5);

for (int i = 0; i < 5; i++)
{
    array.Add(i);
}

foreach (int i in array)
{
    Console.WriteLine(i);
}
