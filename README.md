Student 1 - Nebojsa Zeljic
- Modeli: Posetilac, Kupovina, Izdavac, PosetilacKnjiga, IzdavacKnjiga, IzdavacAutor
- DAO: PosetilacDAO, PosetilacKnjigaDAO, IzdavacDAO, IzdavacAutorDAO, IzdavacKnjigaDAO
- Posetilac u konzoli: #prikaz_posetilaca, #dodavanje_posetioca, #izmena_posetioca, #brisanje_posetioca
- Knjige u konzoli: #dodavanje_knjige, #izmena_knjige
- GUI: Menubar, Statusbar, About prozor
- MVC: PosetilacController
- Posetilac GUI: #prikaz_posetilaca, #dodavanje_posetioca, #izmena_posetioca, #brisanje_posetioca
- Knjiga GUI:  #dodavanje_knjige, #izmena_knjige
  
Student 2 - Mila Damjanovic
- Modeli: Adresa, Autor, Knjiga, AutorKnjiga (#adresa, #autor, #knjiga)
- Storage (putanja preko Path.DirectorySeparatorChar)
- DAO: AdresaDAO, AutorDAO, KnjigaDAO, AutorKnjigaDAO
- Povezivanje objekata nakon ucitavanja (Core/Utils/Povezivanje)
- Konzola: ConsoleViewUtils, glavni meni
- Autori u konzoli: #prikaz_autora, #dodavanje_autora, #izmena_autora, #brisanje_autora
- Knjige u konzoli: #prikaz_knjiga, #brisanje_knjige
- GUI: WPF projekat, zajednicki Data folder, Observer, AutorDTO, KnjigaDTO
- MVC: AutorController, KnjigaController
- #glavni_prozor
- #toolbar (ikonice, tooltipovi, mnemonici, akceleratori Ctrl+N/E/B/F, rad nad aktivnim tabom)
- #prikaz_autora, #prikaz_knjiga
- #dodavanje_autora, #izmena_autora (modalni dijalozi, DatePicker, validacija)
- #brisanje_autora, #brisanje_knjige (potvrda Da/Ne, brisanje veza sa autorima, listama zelja i kupovinama)
