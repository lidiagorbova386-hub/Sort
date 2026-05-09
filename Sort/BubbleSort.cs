public class BubbleSort
{
    public static void Log(int[] array)
    {
        string result= "";
        for (int i =0; i < array.Length; i++)
        {
          result += array[i] +" ";
        }
        System.Console.WriteLine(result);
    }
    public static (int,int) Sort(int[] array)
    {
        int compCount = 0;
        int swapCount =0;
       //Log(array);
       int n=array.Length;
       for(int i=0; i<n; i++)
       {
        for(int j=0; j<n -1-i; j++)
        { 
            //Log(array);
            compCount++;
            if(array[j] > array[j+1])
            {
                swapCount++;
                int temp=array[j];
                array[j]=array[j+1];
                array[j+1]=temp;
            }
    
        }

       }
       //Log(array);
       return (compCount,swapCount);
    }

}
