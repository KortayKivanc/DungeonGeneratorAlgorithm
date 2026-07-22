# c-sharp procedural dungeon generation project made in UNITY

## A fully functional EXAMPLE project written in C-sharp made for learning purposes

In this project I wanted to test myself if I could write my own procedural dungeon generation script on my own with no guides on it. It took 2 Months as I had to study for my finals for 2 weeks and take them for 2 weeks totaling my average spent time on this project to 1 month.
Of course it could have been done faster if didn't have a lot of off days during the one month as well. 

### No AI was used during this project.


--------------
What it does is,
1- Generates a grid map in a pre-defined size.
2- Uses pre-made/defined 2D rooms
3- Circles around open doors on the grid and chooses among them randomly
4- Chooses a random room for the said door and checks if it has any door facing the correct way and adds all the doors that checks out into a temporary list.
5- Calculates the placement position.
6- Tries to place the room and checks if it fits in the area.
7- Repeats until either it runs out of pre-set attempt limit or places as many rooms as we decided in the settings.

![Generated dungeon](img/ssone.png)
![Generated dungeon](img/sstwo.png)