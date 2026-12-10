//JOSHUA P FADRIQUELA  BUBBLE SORT ALGORITHM
import java.util.Scanner; // i used the import scanner tool so that the program can read keyboard input.

public class BubbleSorttype { 
    public static void main(String[] args) { 
        Scanner scanner = new Scanner(System.in); // Creates a Scanner object to listen for input from the console using systemin.
        int[] A = new int[5]; // Creates an empty array named 'A' that can hold exactly 5 integer numbers.
        int n = A.length; // Creates a variable 'n' and sets it to the length of array 'A' (which is only 5).

        System.out.println("Enter 5 numbers:"); // Prints instructions to the screen telling the user what to do.
        for (int i = 0; i < n; i++) { // Starts a loop that will run exactly 5 times (from 0 to 4).
            System.out.print("Number " + (i + 1) + ": "); // Prints "Number 1: ", "Number 2: ", etc., on the output.
            A[i] = scanner.nextInt(); // Pauses the program, waits for you to type a number and hit enter, then saves it into the array.
        } 

        System.out.print("\nUnsorted Array: "); // Prints the label for the unsorted array (the \n creates space).
        for (int num : A) { // Starts a loop that goes through every single number currently saved in array 'A' (the one you typed).
            System.out.print(num + " "); // Prints each number followed by a space so they don't squish together.
        } 
        System.out.println(); // skips a line to make space for the sorted array.

        // The Bubble Sort Algorithm
        for (int i = 0; i < n; i++) { // Outer loop keeps the sorting going for the number of elements in the array.
            for (int j = 0; j < n - i - 1; j++) { // Inner loop compares side by side elements, ignoring the ones already sorted at the end.
                if (A[j] > A[j + 1]) { // Checks if the left number is bigger than the right number.
                    // Swaps the elements if they are in the wrong order
                    int swap = A[j]; // Saves the left number in a temporary variable named 'swap' so we don't lose it.
                    A[j] = A[j + 1]; // Overwrites the left number with the smaller right number.
                    A[j + 1] = swap; // Puts the saved larger number into the right spot, completing the swap.
                } 
            } 
        } 

        System.out.print("Sorted Array: "); // Prints the label for the sorted output.
        for (int num : A) { // Starts a loop to go through every single number in the now sorted array.
            System.out.print(num + " "); // Prints each sorted number followed by a space.
        } 
        
        
    } 
} 