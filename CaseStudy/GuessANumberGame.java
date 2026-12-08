import java.util.Random;
import java.util.Scanner;

public class GuessANumberGame {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        int secret = new Random().nextInt(10) + 1;

        System.out.println("Welcome to the Guess A Number Game!");
        System.out.println("You are given three tries to guess the number!");
        System.out.println();

        int tries = 1;
        boolean won = false;

        while (tries <= 3) {
            System.out.print("Guess a number between 1 and 10, Try number " + tries + ": ");
            int guess = sc.nextInt();

            if (guess == secret) {
                System.out.println("Correct Guess!");
                System.out.println();
                System.out.println("Job well done!");
                won = true;
                break;
            } else {
                System.out.println("Wrong Guess!");
            }

            tries++;
        }

        if (!won) {
            System.out.println();
            System.out.println("The correct number is " + secret + ", Better luck next time!");
        }

        sc.close();
    }
}
