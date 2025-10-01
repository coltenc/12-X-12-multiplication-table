//set the row and column values.
int row = 12;
int column = 12;

//makes the based numbers for the rows.
for (int x = 1; x <= row; x++)
{
    //sets the base number for columns
    for (int y = 1; y <= column; y++)
    {
        //multiplies the row to the column to get the numbers for the table.
        int z = x * y;
        Console.Write($"|{z}|" + "    ");
        // asks if y is equal to 12 to stop the code and if it is under 12 it will add go to the next line to add the spacing line.
        if (y == 12)
        {
            Console.WriteLine();
            Console.WriteLine("--------------------------------------------------------------------------------------------------");
        }
    }
    //stops the code.
    Console.WriteLine();
}