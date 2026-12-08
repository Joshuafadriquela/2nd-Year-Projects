import java.util.Scanner;
public class StringCount { 
    
    public static void main(String[] args) {

        Scanner sc = new Scanner(System.in);

        System.out.print("Enter a string: ");
        String line = sc.nextLine();

        int letters = 0;
        int digits = 0;
        int others = 0;

        for (int i = 0; i < line.length(); i++) {
            char ch = line.charAt(i);

            if (Character.isLetter(ch)) {
                letters++;
            } else if (Character.isDigit(ch)) {
                digits++;
            } else {
                others++;
            }
        }
        System.out.println("Total characters: " + line.length());
        System.out.println("Letters: " + letters);
        System.out.println("Digits: " + digits);
        System.out.println("Other characters: " + others);

        sc.close();
    }
}