//JOSHUA P. FADRIQUELA   DIT 2-2
import java.util.Scanner;
public class BankATMSystemdraft {
    
  public static void main(String[] args) {
   Scanner scan = new Scanner(System.in);
   int balance = 100000;
   boolean running = true;

   while (running) {
   System.out.println("\n******************************");
   System.out.println("  Welcome to the ABC BANK  ");
   System.out.println("******************************");
   System.out.println("B - Check for Balance");
   System.out.println("D - Make Deposit");
   System.out.println("W - Make Withdraw");
   System.out.println("Q - Quit");
   String option;

    do {
    System.out.print("\nSelect an option: ");
    option = scan.next();

    if (!option.matches("(?i)[BDWQ]")) {
        System.out.println("\nInvalid entry, enter any valid option: B/D/W/Q");
    }
      } while (!option.matches("(?i)[BDWQ]"));

    char choice = option.charAt(0);

   switch (choice) {
    case 'B', 'b':
      System.out.println("\nYour current balance is " + balance );
      break;

    case 'D', 'd':
      System.out.println("\nYour current balance is " + balance + "\n");
      System.out.print("Enter amount to deposit: ");

        if (scan.hasNextInt()) {
         int depositAmount = scan.nextInt();

            if (depositAmount <= 0) {
            System.out.println("\nDeposit amount must be greater than zero.");
            }else if (depositAmount > 500000) {
            System.out.println("\nDeposit amount must not be greater than 500,000.");
            }else {
            balance += depositAmount;
            System.out.println("\nDeposit Transaction is successfully completed");
            System.out.println("\nYour new balance is " + balance);
      }
       } else {
        System.out.println("\nInvalid input. Please enter a valid amount.");
        scan.next(); 
       }
          break;
      
    case 'W', 'w':
    System.out.println("\nYour current balance is " + balance);
    System.out.print("\nEnter amount to withdraw: ");

    if (!scan.hasNextInt()) {
        System.out.println("Invalid input. Please enter a valid amount.");
        scan.next();
        break;
    }
    int withdrawAmount = scan.nextInt();
    if (withdrawAmount <= 0) {
        System.out.println("Withdrawal amount must be greater than zero.");
    }
    else if (withdrawAmount % 100 != 0) {
        System.out.println("Withdrawal amount must be divisible by 100.");
    }
    else if (withdrawAmount > balance) {
        System.out.println("Withdrawal amount must NOT be greater than " + balance);
    }
    else {
        balance -= withdrawAmount;
        System.out.println("\nWithdrawal Transaction is successfully completed");
        System.out.println("\nYour new balance is " + balance);
    }

    break;

    case 'Q', 'q':
      running = false;
      System.out.println("\nThank you for using the program. Goodbye!");
      break;
    
   }

    if (running) {

      String anotherTransaction;

      while (true) {
        System.out.print("\nWant to transact another? (Y/N): ");
        anotherTransaction = scan.next();
        if (anotherTransaction.equalsIgnoreCase("N")) { 
          running = false;
          System.out.println("\nThank you for using the program. Goodbye!");
          break;
        } else if(anotherTransaction.equalsIgnoreCase("Y")) {
          running = true;
          break;
        } else {
          System.out.println("\nInvalid entry, enter Y or N only.");
        }
      }

    }   

   }
   scan.close();
 }
}
