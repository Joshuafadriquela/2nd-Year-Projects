import java.util.Scanner;
public class InputSum {
    
    public static void main(String[] args) {

       Scanner scan = new Scanner (System.in);
      System.out.print("Input a number of terms: ");
      int opt = scan.nextInt();
      int num;
      int sum = 0;
      System.out.println("\nThe first " + opt + " natural numbers are:");
      for (num = 1;num <= opt ; num++ ) {
        System.out.print(num + " ");
        sum += num;

      }
     
      System.out.println("\n\nThe sum of the natural numbers is: " + sum);
     
 scan.close();
    }
}
