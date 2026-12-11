#include <iostream>
#include <iomanip>
using namespace std;

const int sizes = 6;

string item[sizes] = {
    "PORK",
    "BEEF",
    "SHRIMP",
    "COKE",
    "ROYAL",
    "SPRITE"
};

double prices[sizes] = {20, 25, 30, 20, 20, 20};

void displayReceipt(int qty[], double &totals)
{
    totals = 0;

    cout << "\n\n            SioMyLove FOOD CART\n\n";
    cout << "------------------------------------------------\n";
    cout << left << setw(15) << "PARTICULARS"
         << setw(15) << "QUANTITY"
         << setw(15) << "AMOUNT" << endl;

    cout << "------------------------------------------------\n";

    for(int i = 0; i < sizes; i++)
    {
        if(qty[i] > 0)
        {
            double amounted = qty[i] * prices[i];
            totals += amounted;

            cout << left << setw(15) << item[i]
                 << setw(15) << qty[i]
                 << fixed << setprecision(2)
                 << amounted << endl;
        }
    }

    cout << "\nTOTAL: " << totals << endl;
    cout << "THANK YOU. COME AGAIN <3.\n";
}

int main()
{
    char chosen;
    double grandeTotal = 0;

    do
    {
        int qty[sizes];

        cout << "\n            SioMyLove FOOD CART\n";
        cout << "\n            WHAT'S YOUR ORDER MA'AM/SIR....\n\n";

        cout << "Enter the number of Pork Siomai ordered (20.00): ";
        cin >> qty[0];

        cout << "Enter the number of Beef Siomai ordered (25.00): ";
        cin >> qty[1];

        cout << "Enter the number of Shrimp Siomai ordered (30.00): ";
        cin >> qty[2];

        cout << "Enter the number of Coke ordered (20.00): ";
        cin >> qty[3];

        cout << "Enter the number of Royal ordered (20.00): ";
        cin >> qty[4];

        cout << "Enter the number of Sprite ordered (20.00): ";
        cin >> qty[5];

        double total;
        displayReceipt(qty, total);

        grandeTotal += total;

        cout << "\nDo you want to continue? (y/n): ";
        cin >> chosen;

    } while(chosen == 'y' || chosen == 'Y');

    cout << "\nGRAND TOTAL = " << fixed << setprecision(2)
         << grandeTotal << endl;

    cout << "JOSHUA P FADRIQUELA" << endl;

    return 0;
}