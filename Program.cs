////1
//bool hasTicket = false;
//bool isVip = true;
//bool hallIsFull = false;
//bool isEmployee = false;

//bool canEnter1 = (hasTicket && !hallIsFull) || isVip || isEmployee;// es mtlianad pirobis mixedvit gavakete
//bool canEnter2 = hasTicket && (!hallIsFull || isVip || isEmployee); //es ki imitom ro tu ticket ar qonda VIP mainc ushvebda 

//Console.WriteLine($"First Case: {canEnter1} \n" +
//    $"Second Case: {canEnter2}");

////2
//bool hasEnoughPlayers = true;
//bool serverOnline = true;
//bool gamePaused = false;
//bool adminMode = false;

//bool canStartGame = (hasEnoughPlayers && serverOnline && !gamePaused) || adminMode;

//Console.WriteLine($"Can start game: {canStartGame}");

////3
//bool isPremium = true;
//bool hasDiscountCode = true;
//bool codeIsValid = false;
//bool orderIsLarge = true;

//bool hasDiscount = isPremium || orderIsLarge && hasDiscountCode && codeIsValid; //aq prchxilebs mnishvneloba ar aqvs

//Console.WriteLine(hasDiscount);

////4
//bool correctPassword = true;
//bool correctPin = true;
//bool accountBlocked = true;
//bool isAdmin = false;


//bool canLogin = (correctPassword && correctPin || isAdmin) && !accountBlocked;

//Console.WriteLine($"Can Login: {canLogin}");

////5
//bool hasTicket = true;
//bool isStudent = false;
//bool hasStudentCard = false;
//bool busIsFull = false;
//bool isDriver = false;

//bool canEnterBus = ((hasTicket && !busIsFull) || isStudent && hasStudentCard && !busIsFull) || isDriver;

//Console.WriteLine(canEnterBus);

////6
//bool hasAccessCard = true;
//bool correctPin = true;
//bool isAdmin = false;
//bool alarmEnabled = false;
//bool emergencyMode = false;

//bool doorOpens = (correctPin && !alarmEnabled && !emergencyMode) || (isAdmin && hasAccessCard);

//Console.WriteLine($"Door opens: {doorOpens}");

////7
//bool isStudent = true;
//bool attendanceGood = true;
//bool homeworkDone = false;
//bool hasPermission = true;
//bool isBanned = false;

//bool canTakeExam = isStudent && (hasPermission || (attendanceGood && homeworkDone)) && !isBanned;

//Console.WriteLine(canTakeExam);

//8