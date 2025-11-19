using static System.Console;
using System;


string TitleMan2 = @"
          ___  ___                _              _____ 
          │  ╲╱  │               (_)            ╱ __  ╲
          │ .  . │ __ _ _ __  ___ _  ___  _ __  `' ╱ ╱'
          │ │╲╱│ │╱ _` │ '_ ╲╱ __│ │╱ _ ╲│ '_ ╲   ╱ ╱  
          │ │  │ │ (_│ │ │ │ ╲__ ╲ │ (_) │ │ │ │.╱ ╱___
          ╲_│  │_╱╲__,_│_│ │_│___╱_│╲___╱│_│ │_│╲_____╱
                                Divergent Interactive
";
WriteLine(TitleMan2);
WriteLine("Press Space to Start!");
while (ReadKey(true).Key != ConsoleKey.Spacebar) { }


string MapDef = @"                 
                           /\                  
                  _       //\\       _        
                _/|\_    //  \\    _/|\_       
              _//___\\__//    \\__//___\\_   
            _//__[]__\\// [][] \\//__[]__\\_ 
           //____[]___//  [][]  \\___[]____\\
          //=========//==========\\=========\\
             || Bazaar |  ????  | Kitchen||
             ||        |        |        ||
             ||        |        |        ||
             ||---||---|---||---|---||---||
             || Bedroom| Atrium | Dining ||
             ||        =        =        ||
             ||        |        |        ||
             ||---||---|---||---|---||---||
             || Library| Foyer  |  Ball  ||
             ||        =    ,   =        ||
             ||        |   |*|  |        ||
             ||________|__||||__|________||         
             ============\\__//============
";

string MapBall = @"                 
                           /\                  
                  _       //\\       _        
                _/|\_    //  \\    _/|\_       
              _//___\\__//    \\__//___\\_   
            _//__[]__\\// [][] \\//__[]__\\_ 
           //____[]___//  [][]  \\___[]____\\
          //=========//==========\\=========\\
             || Bazaar |  ????  | Kitchen||
             ||        |        |        ||
             ||        |        |        ||
             ||---||---|---||---|---||---||
             || Bedroom| Atrium | Dining ||
             ||        =        =        ||
             ||        |        |        ||
             ||---||---|---||---|---||---||
             || Library| Foyer  |  Ball  ||
             ||        =        =   ,    ||
             ||        |        |  |*|   ||
             ||________|__||||__|________||         
             ============\\__//============
";

string MapDining = @"                 
                           /\                  
                  _       //\\       _        
                _/|\_    //  \\    _/|\_       
              _//___\\__//    \\__//___\\_   
            _//__[]__\\// [][] \\//__[]__\\_ 
           //____[]___//  [][]  \\___[]____\\
          //=========//==========\\=========\\
             || Bazaar |  ????  | Kitchen||
             ||        |        |        ||
             ||        |        |        ||
             ||---||---|---||---|---||---||
             || Bedroom| Atrium | Dining ||
             ||        =        =   ,    ||
             ||        |        |  |*|   ||
             ||---||---|---||---|---||---||
             || Library| Foyer  |  Ball  ||
             ||        =        =        ||
             ||        |        |        ||
             ||________|__||||__|________||         
             ============\\__//============
";

string MapKitchen = @"                 
                           /\                  
                  _       //\\       _        
                _/|\_    //  \\    _/|\_       
              _//___\\__//    \\__//___\\_   
            _//__[]__\\// [][] \\//__[]__\\_ 
           //____[]___//  [][]  \\___[]____\\
          //=========//==========\\=========\\
             || Bazaar |  ????  | Kitchen||
             ||        |        |   ,    ||
             ||        |        |  |*|   ||
             ||---||---|---||---|---||---||
             || Bedroom| Atrium | Dining ||
             ||        =        =        ||
             ||        |        |        ||
             ||---||---|---||---|---||---||
             || Library| Foyer  |  Ball  ||
             ||        =        =        ||
             ||        |        |        ||
             ||________|__||||__|________||         
             ============\\__//============
";

string MapLibrary = @"                 
                           /\                  
                  _       //\\       _        
                _/|\_    //  \\    _/|\_       
              _//___\\__//    \\__//___\\_   
            _//__[]__\\// [][] \\//__[]__\\_ 
           //____[]___//  [][]  \\___[]____\\
          //=========//==========\\=========\\
             || Bazaar |  ????  | Kitchen||
             ||        |        |        ||
             ||        |        |        ||
             ||---||---|---||---|---||---||
             || Bedroom| Atrium | Dining ||
             ||        =        =        ||
             ||        |        |        ||
             ||---||---|---||---|---||---||
             || Library| Foyer  |  Ball  ||
             ||    ,   =        =        ||
             ||   |*|  |        |        ||
             ||________|__||||__|________||         
             ============\\__//============
";

string MapBedroom = @"                 
                           /\                  
                  _       //\\       _        
                _/|\_    //  \\    _/|\_       
              _//___\\__//    \\__//___\\_   
            _//__[]__\\// [][] \\//__[]__\\_ 
           //____[]___//  [][]  \\___[]____\\
          //=========//==========\\=========\\
             || Bazaar |  ????  | Kitchen||
             ||        |        |        ||
             ||        |        |        ||
             ||---||---|---||---|---||---||
             || Bedroom| Atrium | Dining ||
             ||   ,    =        =        ||
             ||  |*|   |        |        ||
             ||---||---|---||---|---||---||
             || Library| Foyer  |  Ball  ||
             ||        =        =        ||
             ||        |        |        ||
             ||________|__||||__|________||         
             ============\\__//============
";

string MapBazaar = @"                 
                           /\                  
                  _       //\\       _        
                _/|\_    //  \\    _/|\_       
              _//___\\__//    \\__//___\\_   
            _//__[]__\\// [][] \\//__[]__\\_ 
           //____[]___//  [][]  \\___[]____\\
          //=========//==========\\=========\\
             || Bazaar |  ????  | Kitchen||
             ||    ,   |        |        ||
             ||   |*|  |        |        ||
             ||---||---|---||---|---||---||
             || Bedroom| Atrium | Dining ||
             ||        =        =        ||
             ||        |        |        ||
             ||---||---|---||---|---||---||
             || Library| Foyer  |  Ball  ||
             ||        =        =        ||
             ||        |        |        ||
             ||________|__||||__|________||         
             ============\\__//============
";

string MapAtrium = @"                 
                           /\                  
                  _       //\\       _        
                _/|\_    //  \\    _/|\_       
              _//___\\__//    \\__//___\\_   
            _//__[]__\\// [][] \\//__[]__\\_ 
           //____[]___//  [][]  \\___[]____\\
          //=========//==========\\=========\\
             || Bazaar |  ????  | Kitchen||
             ||        |        |        ||
             ||        |        |        ||
             ||---||---|---||---|---||---||
             || Bedroom| Atrium | Dining ||
             ||        =    ,   =        ||
             ||        |   |*|  |        ||
             ||---||---|---||---|---||---||
             || Library| Foyer  |  Ball  ||
             ||        =        =        ||
             ||        |        |        ||
             ||________|__||||__|________||         
             ============\\__//============
";

string MapBoss = @"                 
                           /\                  
                  _       //\\       _        
                _/|\_    //  \\    _/|\_       
              _//___\\__//    \\__//___\\_   
            _//__[]__\\// [][] \\//__[]__\\_ 
           //____[]___//  [][]  \\___[]____\\
          //=========//==========\\=========\\
             || Bazaar |  King  | Kitchen||
             ||        |    ,   |        ||
             ||        |   |*|  |        ||
             ||---||---|---||---|---||---||
             || Bedroom| Atrium | Dining ||
             ||        =        =        ||
             ||        |        |        ||
             ||---||---|---||---|---||---||
             || Library| Foyer  |  Ball  ||
             ||        =        =        ||
             ||        |        |        ||
             ||________|__||||__|________||         
             ============\\__//============
";


ShowFoyer();

void ShowFoyer()
{
    while(true)
    {
    
    WriteLine(MapDef);   // 👈 using the string
    WriteLine();
    WriteLine("Which room would you like to go?");
    WriteLine("1. Go to the Ballroom");
    WriteLine("2. Go to the Atrium");
    WriteLine("3. Go to the Library");
    WriteLine("4. To exit the game");

    
    string choice = ReadLine();

    if (choice == "1")
    {
    
        ShowBallroom();
        
    }
    else if (choice == "2")
    {
        ShowAtrium();
        
    }
        else if (choice == "3")
    {
        ShowLibrary();
        
    }
    else if (choice == "4")
        {
            ExitGame();
        }
    else
        {
            WriteLine("That is not a choice, try again!");
            
        }
    }
}


void ShowBallroom()
{
    while(true)
    {

    Clear();
    WriteLine(MapBall);   // 👈 using the string
    WriteLine();
    WriteLine("1. Go to the Foyer");
    WriteLine("2. Go to the Dining room");
    WriteLine("3. Exit the game");
    

    string choice = ReadLine();

    if (choice == "1")
    {
        ShowFoyer();
        break;
    }
    else if (choice == "2")
    {
        ShowDining();       
    }
    else if (choice == "3")
    {
            ExitGame();
    }
    else
        {
            WriteLine("That is not a choice, try again!");
        
        }
    }
}

void ShowAtrium()
{
    while(true)
    {

    Clear();
    WriteLine(MapAtrium);   // 👈 using the string
    WriteLine();
    WriteLine("1. Go to the Foyer");
    WriteLine("2. Go to the Dining room");
    WriteLine("3. Go to the Bedroom");
    WriteLine("4. Exit the game");
    WriteLine("Input the code to secret door:");
    

    string choice = ReadLine();

    if (choice == "1")
    {
        ShowFoyer();
        
    }
    else if (choice == "2")
    {
        ShowDining();            
    }
        else if (choice == "3")
    {
        ShowBedroom();            
    }
    else if (choice == "4")
    {
        ExitGame();
    }
        else if (choice == "1942")
    {
        ShowKing();            
    }
    else
    {
        WriteLine("That is not a choice, try again!");
        
    }
    }
}

void ShowDining()
{
    while(true)
    {

    Clear();
    WriteLine(MapDining);   // 👈 using the string
    WriteLine();
    WriteLine("1. Go to the Atrium");
    WriteLine("2. Go to the Ballroom");
    WriteLine("3. Go to the Kitchen");
    WriteLine("4. Exit the Game");
    
    string choice = ReadLine();

    if (choice == "1")
    {
        ShowAtrium();
        
    }
    else if (choice == "2")
    {
        ShowBallroom();
        
    }
    else if (choice == "3")
    {
        ShowKitchen();           
    }
    else if (choice == "4")
    {
        ExitGame();
    }
    else
    {
        WriteLine("That is not a choice, try again!");
        
    }
    }
}

void ShowKitchen()
{
    while(true)
    {

    Clear();
    WriteLine(MapKitchen);   // 👈 using the string
    WriteLine();
    WriteLine("1. Go to the Dining room");
    WriteLine("2. Exit the game");
    
    
    string choice = ReadLine();

    if (choice == "1")
    {
        ShowDining();
        
    }
    else if (choice == "2")
    {
        ExitGame();
    }
    else
    {
        WriteLine("That is not a choice, try again!");
        
    }
    }
}

void ShowBedroom()
{
    while(true)
    {

    Clear();
    WriteLine(MapBedroom);   // 👈 using the string
    WriteLine();
    WriteLine("1. Go to the Atrium");
    WriteLine("2. Go to the Library");
    WriteLine("3. Go to the Bazaar");
    WriteLine("4. Exit the game");
    
    string choice = ReadLine();

    if (choice == "1")
    {
        ShowAtrium();
        
    }
    else if (choice == "2")
    {
        ShowLibrary();
        
    }
    else if (choice == "3")
    {
        ShowBazaar();           
    }
    else if (choice == "4")
    {
        ExitGame();
    }
    else
    {
        WriteLine("That is not a choice, try again!");
        
    }
    }
}

void ShowBazaar()
{
    while(true)
    {

    Clear();
    WriteLine(MapBazaar);   // 👈 using the string
    WriteLine();
    WriteLine("1. Go to the Bedroom");
    WriteLine("2. Exit the game");
    
    
    string choice = ReadLine();

    if (choice == "1")
    {
        ShowBedroom();
        
    }
    else if (choice == "2")
    {
        ExitGame();
    }
    else
    {
        WriteLine("That is not a choice, try again!");
        
    }
    }
}

void ShowLibrary()
{
    while(true)
    {

    Clear();
    WriteLine(MapLibrary);   // 👈 using the string
    WriteLine();
    WriteLine("1. Go to the Foyer");
    WriteLine("2. Go to the Bedroom");
    WriteLine("3. Exit the game");
    

    string choice = ReadLine();

    if (choice == "1")
    {
        ShowFoyer();
        break;
    }
    else if (choice == "2")
    {
        ShowBedroom();       
    }
        else if (choice == "3")
    {
        ExitGame();
    }
    else
        {
            WriteLine("That is not a choice, try again!");
            
        }
    }
}


void ShowKing()
{
    while(true)
    {

    Clear();
    WriteLine(MapBoss);   // 👈 using the string
    WriteLine();
    WriteLine("1. Go back to the Atrium");
    WriteLine("2. Fight the Skeleton King!");
    WriteLine("3. Exit the game");
    

    string choice = ReadLine();

    if (choice == "1")
    {
        ShowAtrium();
        break;
    }
    else if (choice == "2")
    {
        ExitGame();
    }
        else if (choice == "3")
    {
        ExitGame();
    }
    else
        {
            WriteLine("That is not a choice, try again!");
            
        }
    }
}

void ExitGame()
{
    WriteLine("Exiting game...");
    Environment.Exit(0); 
}
