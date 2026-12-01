# ProjecteKanban — Simulador Kanban

Aplicació d'escriptori per a la gestió visual de tasques basada en la metodologia **Kanban**, desenvolupada en **C#** i **WPF (.NET Framework 4.8)** seguint el patró arquitectònic **MVVM** (*Model - View - ViewModel*).

## Equip i rols
* **Lluc Bassó** — *Scrum Master* i Desenvolupador
* **Arnau Puig** — Desenvolupador

---

## Entorn tècnic i eines
* **Llenguatge i framework:** C# · WPF (.NET Framework 4.8) · Visual Studio
* **Arquitectura:** MVVM (separació en capes de dades, lògica de presentació i interfície)
* **Emmagatzematge (v1):** Gestió de dades en memòria (preparat per incorporar persistència local en sprints posteriors)
* **Gestió i control de versions:** Jira · Git · GitHub · Google Drive

---

## Arquitectura del projecte

~~~~text
ProjecteKanban/
├── Models/          # Entitats del domini (Tasca, ColumnaEstat, Responsable, Prioritat)
├── ViewModels/      # Estat de pantalla, col·leccions reactives i lògica de presentació
├── Views/           # Interfícies gràfiques XAML (MainWindow, formularis i gestió)
├── Services/        # Accés i gestió de dades en memòria
├── Helpers/         # Utilitats MVVM (INotifyPropertyChanged, RelayCommand, convertidors)
└── App.xaml         # Punt d'entrada de l'aplicació
~~~~

---

## Metodologia de treball (Git i Jira)
* **Conventional Commits:** Commits descriptius en català seguint el format `<tipus>(<àmbit>): <descripció>` (`chore`, `feat`, `fix`, `docs`, `refactor`, `style`).
* **Versionat per Sprints:** Etiquetes anotades al repositori al tancament de cada sprint (`Sprint1`, `Sprint2`, etc.).

---

## Seguiment per Sprints

### Sprint 1 *(Durada: 2 setmanes — En curs)*
**Objectiu:** Configurar i compartir l'entorn de treball (Google Drive, Jira i GitHub), crear el projecte base en WPF i tancar tant el disseny visual de les pantalles com l'arquitectura de classes abans de programar les funcionalitats.

#### Tasques realitzades i progrés
* **[PK-9] Configuració de l'entorn i rols Scrum** *(Lluc / Arnau)*:
  * Creació i compartició de l'espai de treball a Google Drive i del tauler a Jira.
  * Creació del repositori `Projecte-Kanban` a GitHub amb `.gitignore` per a Visual Studio i definició de les convencions de commits.
  * Creació de la solució `ProjecteKanban` en `.NET Framework 4.8` amb l'estructura de carpetes MVVM i reubicació de `MainWindow.xaml` dins de `Views/`.
* **[PK-12] Arquitectura del programa i Diagrama de Classes UML** *(Arnau)*:
  * Disseny del diagrama UML amb les entitats principals (`ColumnaEstat`, `Tasca`, `Responsable` i l'enumeració `Prioritat`), les seves relacions i regles de negoci.
  * Inici de la implementació de la capa `Models/` al repositori (`Prioritat.cs` i `ColumnaEstat.cs`).
* **[PK-10] Disseny de les pantalles de l'aplicació** *(Lluc)*:
  * Elaboració dels prototipus (*wireframes*) de la pantalla principal amb les tres columnes base (*To Do*, *In Progres*, *Done*), el formulari de creació/edició de tasques i la gestió de responsables.
* **[PK-11 / PK-31] Documentació i seguiment de l'Sprint 1** *(Lluc — En curs)*:
  * Redacció del *Backlog 1* i informe de seguiment amb evidències de Jira i GitHub.