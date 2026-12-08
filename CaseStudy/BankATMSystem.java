//Program by JOSHUA P. FADRIQUELA   DIT 2-2    11/10/2026
import java.io.IOException;
import java.util.Scanner;

public class BankATMSystem {

    public static void main(String[] args) throws IOException, InterruptedException {
        Scanner scan = new Scanner(System.in);
        long bal = 100000L;
        boolean isRunning = true;
        boolean BackOp = false; 
        String indent = " ".repeat(35);           

        while (isRunning) {
            new ProcessBuilder("cmd", "/c", "cls")
                    .inheritIO()
                    .start()
                    .waitFor();

            System.out.println("\n\n");
            System.out.println(indent + "Welcome to ABC Bank\n" + indent + "ATM System\n");
            System.out.println(indent + "[B] Check Balance");
            System.out.println(indent + "[D] Make Deposit");
            System.out.println(indent + "[W] Make Withdrawal");
            System.out.println(indent + "[Q] Quit");
            System.out.println();

            String option;
            do {
                System.out.print(indent + "Select an option (B/D/W/Q): ");
                option = scan.next();
                if (!option.matches("(?i)[BDWQ]")) {
                    System.out.println("\n" + indent + "Invalid entry. Enter B/D/W/Q only.\n");
                }
            } while (!option.matches("(?i)[BDWQ]"));

            char choice = Character.toUpperCase(option.charAt(0));
            BackOp = false;
            new ProcessBuilder("cmd", "/c", "cls")
                    .inheritIO()
                    .start()
                    .waitFor();

            switch (choice) {
                case 'B':
                    System.out.println("\n");
                    System.out.println(indent + "ABC BANK - BALANCE INQUIRY");
                    System.out.println(indent + "Current Balance: " + String.format("%,d", bal));
                    System.out.println();
                    break;

                case 'D':
                    System.out.println("\n");
                    System.out.println(indent + "ABC BANK - DEPOSIT");
                    System.out.println(indent + "Current Balance: " + String.format("%,d", bal));
                    System.out.println();
                    long depositAmount = 0;
                    while (true) {
                        System.out.println(indent + "(Or type BACK to return to menu)");
                        System.out.print(indent + "Enter amount to deposit: ");
                        if (scan.hasNext("BACK")) {
                            scan.next();
                            BackOp = true;
                            break;
                        }
                        if (scan.hasNextLong()) {
                            depositAmount = scan.nextLong();
                            if (depositAmount <= 0) {
                                System.out.println("\n" + indent + "Deposit amount must be greater than zero.");
                            } else if (depositAmount > 500000) {
                                System.out.println("\n" + indent + "Maximum deposit amount is PHP 500,000.");
                            } else if (depositAmount > Long.MAX_VALUE - bal) {
                                System.out.println("\n" + indent + "Deposit amount exceeds maximum balance limit.");
                            } else {
                                bal += depositAmount;
                                break;
                            }
                        } else {
                            scan.next();
                            System.out.println("\n" + indent + "Invalid input. Please enter numbers only.");
                        }
                    }
                    if (BackOp) {
                        break;
                    }
                    System.out.println("\n" + indent + "Deposit successful!");
                    System.out.println(indent + "Deposited Amount: " + String.format("%,d", depositAmount));
                    System.out.println(indent + "New Balance: " + String.format("%,d", bal));
                    System.out.println();
                    break;

                case 'W':
                    System.out.println("\n");
                    System.out.println(indent + "ABC BANK - WITHDRAWAL");
                    System.out.println(indent + "Current Balance: " + String.format("%,d", bal));
                    System.out.println();
                    long withdrawAmount = 0;
                    while (true) {
                        System.out.println(indent + "(Or type BACK to return to menu)");
                        System.out.print(indent + "Enter amount to withdraw: ");
                        if (scan.hasNext("BACK")) {
                            scan.next();
                            BackOp = true;
                            break;
                        }
                        if (scan.hasNextLong()) {
                            withdrawAmount = scan.nextLong();
                            if (withdrawAmount <= 0) {
                                System.out.println("\n" + indent + "Withdrawal amount must be greater than zero.");
                            } else if (withdrawAmount % 100 != 0) {
                                System.out.println("\n" + indent + "Withdrawal amount must be divisible by 100.");
                            } else if (withdrawAmount > bal) {
                                System.out.println("\n" + indent + "Insufficient balance. Maximum withdrawal amount is "
                                        + String.format("%,d", bal));
                            } else {
                                bal -= withdrawAmount;
                                break;
                            }
                        } else {
                            scan.next();
                            System.out.println("\n" + indent + "Invalid input. Please enter numbers only.");
                        }
                    }
                    if (BackOp) {
                        break;
                    }
                    System.out.println("\n" + indent + "Withdrawal successful!");
                    System.out.println(indent + "Withdrawn Amount: " + String.format("%,d", withdrawAmount));
                    System.out.println(indent + "Remaining Balance: " + String.format("%,d", bal));
                    System.out.println();
                    break;

                case 'Q':
                    while (true) {
                        System.out.print("\n\n\n" + indent + "Do you really want to terminate this program? (Y/N): ");
                        String confirm = scan.next();

                            if (confirm.equalsIgnoreCase("Y")) {
                                isRunning = false;
                        System.out.println("\n" + indent + "Thank you for using ABC Bank ATM <3");
                        break;
                    } else if (confirm.equalsIgnoreCase("N")) {
                        BackOp = true;
                        break;
                    } else {
                        System.out.println("\n" + indent + "Invalid entry, enter Y or N only.\n");
        }
    }

    break;
            }

            if (isRunning && !BackOp) {
                while (true) {
                    System.out.print(indent + "Want to Transact Again? (Y/N): ");
                    String anotherTrans = scan.next();
                    if (anotherTrans.equalsIgnoreCase("N")) {
                        isRunning = false;
                        new ProcessBuilder("cmd", "/c", "cls")
                                .inheritIO()
                                .start()
                                .waitFor();
                        System.out.println("\n" + indent + "Thank you for using JPF Bank ATM. <3");
                        System.out.println(indent + "Goodbye! <3\n");
                        break;
                    } else if (anotherTrans.equalsIgnoreCase("Y")) { 
                        break;
                    } else {
                        System.out.println("\n" + indent + "Invalid entry. Enter Y/N only.\n");
                    }
                }
            }
        }
        scan.close();
    }
}
