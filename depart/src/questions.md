## Question 1 · Factory Method. 
#### Comparez, dans le code de départ puis dans votre version, ce qu'il faut faire pour ajouter le ferry : quelles classes faut-il créer, et lesquelles faut-il modifier ? Quel principe de conception votre version respecte-t-elle ? Indiquez une limite de votre solution.

Dans le code de départ, ajouter le ferry demandait de créer ReservationFerry et GuichetFerry et de modifier ServiceReservation pour ajouter un cas "ferry" dans le switch. 

Dans ma version, il suffit de créer ces deux classes et on ne touche à aucune classe existante : chaque guichet décide lui-même de la réservation à fabriquer. 

Cela respecte le principe ouvert/fermé, car ServiceReservation est ouverte à l'extension (on ajoute de nouveaux guichets) mais fermée à la modification. 

La limite de cette solution est qu'il faut une classe guichet par type de transport, donc le nombre de classes grandit avec le catalogue. De plus, l'appelant doit toujours savoir quel guichet instancier (new GuichetFerry()) : le choix du type n'a pas disparu, il a simplement été déplacé vers le client.

## Question 2 · Builder. 
#### Pourquoi passer par un ConstructeurSejour plutôt que de rendre public le constructeur de Sejour, qui compte huit paramètres ? Donnez un exemple de situation où un Builder serait superflu.

Le constructeur de Sejour a huit paramètres, dont plusieurs partage le même type : une inversion d'arguments compile et donne un séjour faux. 
Le Builder nomme chaque valeur par son étape (Vers, Du...), ce qui gère les valeurs par défaut et centralise la validation dans Construire. 

Un Builder serait superflu pour un objet simple aux paramètres tous obligatoires, comme Offre(hebergement, prixTotal).

## Question 3 · Adapter. Hotelio 
#### modifie son API : ses prix sont désormais exprimés en dollars. Quelles classes devez-vous modifier, et pourquoi les autres ne sont-elles pas concernées ? Votre adaptateur traite une panne comme une absence d'offre : quel inconvénient ce choix présente-t-il ?

Seule AdaptateurHotelio est à modifier car elle convertit les dollars en euros avant de créer l'Offre.

Les autres classes ne connaissent que IFournisseurHebergement et utilise déjà en euros, HotelioClient appartient au prestataire. 

L'inconvénient de traiter la panne comme une absence d'offre est quon ne distingue plus "aucun hôtel" de "service en panne", donc on peut afficher une meilleure offre qui n'en est pas une, sans alerte.

## Question 4 · Decorator. 
#### Avec l'ancienne conception, combien de classes aurait-il fallu écrire pour proposer toutes les combinaisons des trois options ? 
#### Combien en avez-vous écrit ? Les formules Assurance(Transfert(séjour)) et Transfert(Assurance(séjour)) ont-elles le même prix ? Expliquez pourquoi, puis indiquez comment garantir que les options sont toujours appliquées dans l'ordre choisi par le service commercial.

/

J'en ai écrit quatre, aucune n'a le même prix, auquel on applique des modificateurs au cas par cas.

## Question 5 · Observer. 
#### Évasion veut également prévenir son service client en cas de retard. Que devez vous créer, et que devez-vous modifier ? Si un abonné lève une exception pendant AnnoncerRetard, que se passe-t-il pour les abonnés suivants ? Proposez une solution.

/

## Question 6 · Nouvelle exigence. 
#### Évasion veut proposer la location de voitures auprès de trois loueurs, qui ont chacun leur propre API. Le client doit pouvoir ajouter des options (GPS, siège enfant, conducteur supplémentaire) et être prévenu si la voiture réservée n'est plus disponible. Quels patterns vus cette semaine utiliseriez-vous, et pour répondre à quel besoin ? Quelles classes existantes faudrait-il modifier, et lesquelles resteraient inchangées ?

/