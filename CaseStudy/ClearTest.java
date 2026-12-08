
public class ClearTest {

    public static void main(String[] args) throws Exception {

        System.out.println("THIS IS THE OLD SCREEN");
        System.out.println("This message should disappear.");

        Thread.sleep(3000);

        // CLEAR THE CONSOLE USING WINDOWS
        new ProcessBuilder("cmd", "/c", "cls")
                .inheritIO()
                .start()
                .waitFor();

        // DISPLAY NEW SCREEN
        System.out.println("+--------------------------------------+");
        System.out.println("|                                      |");
        System.out.println("|             ABC BANK ATM             |");
        System.out.println("|                                      |");
        System.out.println("+--------------------------------------+");

    }
}
