

🧪 Problem: The Slughorn Potion Workshop

Professor Slughorn has finally modernized his potions classroom. 
He needs a backend system to run his workshop. 

Here's what it needs to support:
Core requirements:

Recipe Book — A catalog of potions (Polyjuice, Felix Felicis, Amortentia, etc). 
	Each recipe has a name, difficulty tier (beginner/intermediate/advanced), a list of required ingredients with quantities, and a brewing duration.

Storeroom — An inventory of ingredients (boomslang skin, lacewing flies, moonstone…). 
	Each ingredient has a name, available quantity, and a magical property category (herb, creature part, mineral, liquid).

Brewing — A student can attempt to brew a potion. 
	The system checks if ingredients are available, deducts them from the storeroom, and creates a brewing session. 
	
	A session progresses through states: Preparing → Brewing → Completed | Failed. Success depends on whether the student's skill level meets the recipe difficulty.

Student Profiles — Each student has a name, house, and skill level (1–5). They have a personal brewing history.