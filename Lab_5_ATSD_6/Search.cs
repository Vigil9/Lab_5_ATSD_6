public static class Search
{
    public static Student InterpolationSearch(Student[] arr, double key)
    {
        int low = 0;
        int high = arr.Length - 1;

        while (low <= high &&
               key >= arr[low].AverageGrade &&
               key <= arr[high].AverageGrade)
        {
            if (low == high)
            {
                if (arr[low].AverageGrade == key)
                    return arr[low];
                return null;
            }

            int pos = low + (int)((key - arr[low].AverageGrade) *
                      (high - low) /
                      (arr[high].AverageGrade - arr[low].AverageGrade));

            if (arr[pos].AverageGrade == key)
                return arr[pos];

            if (arr[pos].AverageGrade < key)
                low = pos + 1;
            else
                high = pos - 1;
        }

        return null;
    }
}