public class InsertionSort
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
        for(int i=1; i <= array.Length -1; i++)
        {
            
            int key = array[i];
            int j = i-1;
            
            compCount+=1; 
            while (j>=0 && array[j]>key)
            {
                swapCount++;
                array[j+1] = array[j];
                //Log(array);
                j--;
                compCount+=1;
            }
            if (array[j + 1] != key)
            {
                 swapCount++;
                 array[j + 1] = key;
           }

            //Log(array);
        }
        return (compCount,swapCount);
     }
}