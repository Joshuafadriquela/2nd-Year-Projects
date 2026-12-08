//Program by JOSHUA P. FADRIQUELA   DIT 2-2  11/05/2026
import java.io.IOException;
import java.util.Scanner;
public class BankATMsys {

    public static void main(String[] args) throws IOException, InterruptedException {

        Scanner scan = new Scanner(System.in);

    long bal = 100000;
    boolean isRunning = true;
    int termiWidth = 120;
    int boxWidth = 50;
    int innerWidth = boxWidth - 2;
    int leftPad = (termiWidth - boxWidth) / 2;

    String indent = " ".repeat(leftPad);
    String border = "+" + "-".repeat(innerWidth) + "+";

        String line;
        int pad;
        int rightPad;
        int promPad;

        while (isRunning) {

            new ProcessBuilder("cmd", "/c", "cls") // For clear screen :)
                    .inheritIO()
                    .start()
                    .waitFor();

            System.out.println(indent + border);
            System.out.println(indent + "|" + " ".repeat(innerWidth) + "|");

            line = "JPF BANK";
            pad = (innerWidth - line.length()) / 2;
            rightPad = innerWidth - pad - line.length();
            System.out.println(indent + "|" + " ".repeat(pad) + line
                    + " ".repeat(rightPad) + "|");

            line = "AUTOMATED TELLER MACHINE";
            pad = (innerWidth - line.length()) / 2;
            rightPad = innerWidth - pad - line.length();
            System.out.println(indent + "|" + " ".repeat(pad) + line
                    + " ".repeat(rightPad) + "|");

            System.out.println(indent + "|" + " ".repeat(innerWidth) + "|");
            System.out.println(indent + border);

            System.out.println(indent + "|" + " ".repeat(innerWidth) + "|");

            line = "[B] Check Balance";
            pad = (innerWidth - line.length()) / 2;
            rightPad = innerWidth - pad - line.length();
            System.out.println(indent + "|" + " ".repeat(pad) + line
                    + " ".repeat(rightPad) + "|");

            line = "[D] Make Deposit";
            pad = (innerWidth - line.length()) / 2;
            rightPad = innerWidth - pad - line.length();
            System.out.println(indent + "|" + " ".repeat(pad) + line
                    + " ".repeat(rightPad) + "|");

            line = "[W] Make Withdraw";
            pad = (innerWidth - line.length()) / 2;
            rightPad = innerWidth - pad - line.length();
            System.out.println(indent + "|" + " ".repeat(pad) + line
                    + " ".repeat(rightPad) + "|");

            line = "[Q] Quit";
            pad = (innerWidth - line.length()) / 2;
            rightPad = innerWidth - pad - line.length();
            System.out.println(indent + "|" + " ".repeat(pad) + line
                    + " ".repeat(rightPad) + "|");

            System.out.println(indent + "|" + " ".repeat(innerWidth) + "|");
            System.out.println(indent + border);


  String option; //Main menu

        do {
            line = "Select an option (B/D/W/Q):";
            promPad = Math.max(0, (termiWidth - line.length()) / 2);

            System.out.print("\n" + " ".repeat(promPad) + line + " ");
            option = scan.next();

             if (!option.matches("(?i)[BDWQ]")) {
                    line = "Invalid entry. Enter B/D/W/Q only.";
                    promPad = Math.max(0,
                            (termiWidth - line.length()) / 2);

                    System.out.println("\n" + " ".repeat(promPad) + line);
                }

            } while (!option.matches("(?i)[BDWQ]"));

            char choice = option.charAt(0);
            new ProcessBuilder("cmd", "/c", "cls")
                    .inheritIO()
                    .start()
                    .waitFor();

    switch (choice) {
        case 'B', 'b':

    System.out.println(indent + border);
    System.out.println(indent + "|" + " ".repeat(innerWidth) + "|");

    line = "JPF BANK - BALANCE INQUIRY";
    pad = (innerWidth - line.length()) / 2;
    rightPad = innerWidth - pad - line.length();
    System.out.println(indent + "|" + " ".repeat(pad) + line
                            + " ".repeat(rightPad) + "|");

    System.out.println(indent + "|" + " ".repeat(innerWidth) + "|");
    System.out.println(indent + border);

    System.out.println(indent + "|" + " ".repeat(innerWidth) + "|");

    line = "Current Balance: PHP " + String.format("%,d", bal);
    pad = (innerWidth - line.length()) / 2;
    rightPad = innerWidth - pad - line.length();
    System.out.println(indent + "|" + " ".repeat(pad) + line
     + " ".repeat(rightPad) + "|");

    System.out.println(indent + "|" + " ".repeat(innerWidth) + "|");
    System.out.println(indent + border);

    break;

        case 'D', 'd':

    System.out.println(indent + border);
    System.out.println(indent + "|" + " ".repeat(innerWidth) + "|");

    line = "JPF BANK - DEPOSIT";
    pad = (innerWidth - line.length()) / 2;
    rightPad = innerWidth - pad - line.length();
    System.out.println(indent + "|" + " ".repeat(pad) + line
     + " ".repeat(rightPad) + "|");

    System.out.println(indent + "|" + " ".repeat(innerWidth) + "|");
    System.out.println(indent + border);

    System.out.println(indent + "|" + " ".repeat(innerWidth) + "|");

    line = "Current Balance: PHP " + String.format("%,d", bal);
    pad = (innerWidth - line.length()) / 2;
    rightPad = innerWidth - pad - line.length();
    System.out.println(indent + "|" + " ".repeat(pad) + line
    + " ".repeat(rightPad) + "|");

    System.out.println(indent + "|" + " ".repeat(innerWidth) + "|");
    System.out.println(indent + border);

    long depositAmount;
         while (true) {

             line = "Enter amount to deposit: PHP";
             promPad = Math.max(0,
             (termiWidth - line.length()) / 2);

             System.out.print("\n" + " ".repeat(promPad)
             + line + " ");

             if (scan.hasNextLong()) {

             depositAmount = scan.nextLong();

             if (depositAmount <= 0) {
             line = "Deposit amount must be greater than zero.";
             promPad = Math.max(0,
             (termiWidth - line.length()) / 2);
             System.out.println(" ".repeat(promPad) + line);
                } else if (depositAmount > 500000) {
                  line = "Maximum deposit amount is PHP 500,000.";
                  promPad = Math.max(0,
                  (termiWidth - line.length()) / 2);
                  System.out.println(" ".repeat(promPad) + line);
                } else if (depositAmount > Long.MAX_VALUE - bal) {
                  line = "Deposit exceeds the maximum supported balance.";
                  promPad = Math.max(0,
                  (termiWidth - line.length()) / 2);
                  System.out.println(" ".repeat(promPad) + line);
                } else {
                        break;
                }

        } else {
        scan.next();
        line = "Invalid input. Please enter numbers only.";
        promPad = Math.max(0,
        (termiWidth - line.length()) / 2);
        System.out.println(" ".repeat(promPad) + line);
            }
         }
        bal += depositAmount;
        System.out.println("\n" + indent + border);
        System.out.println(indent + "|" + " ".repeat(innerWidth) + "|");
        line = "DEPOSIT SUCCESSFUL!";
        pad = (innerWidth - line.length()) / 2;
        rightPad = innerWidth - pad - line.length();
        System.out.println(indent + "|" + " ".repeat(pad) + line
        + " ".repeat(rightPad) + "|");

        System.out.println(indent + "|" + " ".repeat(innerWidth) + "|");
        System.out.println(indent + border);

          System.out.println(indent + "|" + " ".repeat(innerWidth) + "|");

        line = "Deposit Amount: PHP " + String.format("%,d", depositAmount);
        pad = (innerWidth - line.length()) / 2;
        rightPad = innerWidth - pad - line.length();
        System.out.println(indent + "|" + " ".repeat(pad) + line
         + " ".repeat(rightPad) + "|");

          line = "New Balance: PHP " + String.format("%,d", bal);
          pad = (innerWidth - line.length()) / 2;
          rightPad = innerWidth - pad - line.length();
          System.out.println(indent + "|" + " ".repeat(pad) + line
          + " ".repeat(rightPad) + "|");

          System.out.println(indent + "|" + " ".repeat(innerWidth) + "|");
          System.out.println(indent + border);
  break;

        case 'W', 'w':
            System.out.println(indent + border);
            System.out.println(indent + "|" + " ".repeat(innerWidth) + "|");
            line = "JPF BANK - WITHDRAWAL";
            pad = (innerWidth - line.length()) / 2;
            rightPad = innerWidth - pad - line.length();
            System.out.println(indent + "|" + " ".repeat(pad) + line
            + " ".repeat(rightPad) + "|");
            System.out.println(indent + "|" + " ".repeat(innerWidth) + "|");
            System.out.println(indent + border);
            System.out.println(indent + "|" + " ".repeat(innerWidth) + "|");

        line = "Current Balance: PHP " + String.format("%,d", bal);
        pad = (innerWidth - line.length()) / 2;
        rightPad = innerWidth - pad - line.length();
        System.out.println(indent + "|" + " ".repeat(pad) + line
        + " ".repeat(rightPad) + "|");
        System.out.println(indent + "|" + " ".repeat(innerWidth) + "|");
        System.out.println(indent + border);

                long withdrawAmount;

     while (true) {
        line = "Enter amount to withdraw: PHP";
        promPad = Math.max(0,
        (termiWidth - line.length()) / 2);
        System.out.print("\n" + " ".repeat(promPad)
            + line + " ");
            if (scan.hasNextLong()) {
                withdrawAmount = scan.nextLong();

            if (withdrawAmount <= 0) {
               line = "Withdrawal amount must be greater than zero.";
               promPad = Math.max(0,
               (termiWidth - line.length()) / 2);
               System.out.println(" ".repeat(promPad) + line);
                }else if (withdrawAmount % 100 != 0) {
                        line = "Withdrawal amount must be divisible by 100.";
                        promPad = Math.max(0,
                        (termiWidth - line.length()) / 2);
                        System.out.println(" ".repeat(promPad) + line);
                         }else if (withdrawAmount > bal) {
                                line = "Insufficient balance. Maximum: PHP "
                                + String.format("%,d", bal);
                                promPad = Math.max(0,
                                (termiWidth - line.length()) / 2);
                                System.out.println(" ".repeat(promPad) + line);
                         }else {
                                break;
                        }
                          } else {
                            scan.next();
                            line = "Invalid input. Please enter numbers only.";
                            promPad = Math.max(0,
                                (termiWidth - line.length()) / 2);

                            System.out.println(" ".repeat(promPad) + line);
                        }
                    }
        bal -= withdrawAmount; 
           System.out.println("\n" + indent + border);
           System.out.println(indent + "|" + " ".repeat(innerWidth) + "|");
           line = "WITHDRAWAL SUCCESSFUL!";
           pad = (innerWidth - line.length()) / 2;
           rightPad = innerWidth - pad - line.length();
           System.out.println(indent + "|" + " ".repeat(pad) + line
           + " ".repeat(rightPad) + "|");
                System.out.println(indent + "|" + " ".repeat(innerWidth) + "|");
                System.out.println(indent + border);
                System.out.println(indent + "|" + " ".repeat(innerWidth) + "|");
                    line = "Withdrawal Amount: PHP " + String.format("%,d", withdrawAmount);
                    pad = (innerWidth - line.length()) / 2;
                    rightPad = innerWidth - pad - line.length();
                    System.out.println(indent + "|" + " ".repeat(pad) + line
                        + " ".repeat(rightPad) + "|");

                    line = "Remaining Balance: PHP " + String.format("%,d", bal);
                    pad = (innerWidth - line.length()) / 2;
                    rightPad = innerWidth - pad - line.length();
                    System.out.println(indent + "|" + " ".repeat(pad) + line
                            + " ".repeat(rightPad) + "|");

             System.out.println(indent + "|" + " ".repeat(innerWidth) + "|");
             System.out.println(indent + border);
                break;

case 'Q', 'q':
   isRunning = false;
     System.out.println(indent + border);
     System.out.println(indent + "|" + " ".repeat(innerWidth) + "|");
     line = "THANK YOU FOR BANKING WITH US! <3";
     pad = (innerWidth - line.length()) / 2;
     rightPad = innerWidth - pad - line.length();
     System.out.println(indent + "|" + " ".repeat(pad) + line
     + " ".repeat(rightPad) + "|");
        System.out.println(indent + "|" + " ".repeat(innerWidth) + "|");
        System.out.println(indent + border);
                break;
            }

        if (isRunning) { //for y/n prompt
           String anotherTransaction;
              while (true) {
                line = "Want to transact another? (Y/N):";
                promPad = Math.max(0,
                (termiWidth - line.length()) / 2);
                System.out.print("\n" + " ".repeat(promPad) + line + " ");
                anotherTransaction = scan.next();
                    if (anotherTransaction.equalsIgnoreCase("N")) {
                                isRunning = false;
                    new ProcessBuilder("cmd", "/c", "cls")
                        .inheritIO()
                        .start()
                        .waitFor();
            System.out.println(indent + border);
            System.out.println(indent + "|" + " ".repeat(innerWidth) + "|");
            line = "THANK YOU FOR BANKING WITH US! <3";
            pad = (innerWidth - line.length()) / 2;
            rightPad = innerWidth - pad - line.length();
            System.out.println(indent + "|" + " ".repeat(pad) + line
              + " ".repeat(rightPad) + "|");

        System.out.println(indent + "|" + " ".repeat(innerWidth) + "|");
        System.out.println(indent + border);
           break;
                }
                    else if (anotherTransaction.equalsIgnoreCase("Y")) {
                        break;
                        }
                                else {
                                 line = "Invalid entry. Enter Y or N only.";
                                 promPad = Math.max(0,
                                 (termiWidth - line.length()) / 2);
                                System.out.println(" ".repeat(promPad) + line);
                    }
                }
            }
        }
        scan.close(); // JOSHUA P. FADRIQUELA   DIT 2-2
    }
}