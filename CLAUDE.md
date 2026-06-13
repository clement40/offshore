# Offshore — Surf Conditions App

## Contexte
Application web de conditions surf avec système d'apprentissage par feedback.
L'app prédit les conditions sur des spots, l'utilisateur note la réalité,
et l'app affine ses prédictions futures pour ce spot dans des conditions similaires.

## Stack
- Frontend : React 18 + TypeScript + Vite + Tailwind CSS (dossier Offshore.UI)
- Backend : ASP.NET Core 8 (C#) + Entity Framework Core (dossier Offshore.Api)
- BDD : PostgreSQL 18 (local sur port 5432)
- Auth : Clerk
- API météo : Open-Meteo Marine (gratuit, sans clé)
- Email : Resend
- IA : Claude API (Anthropic)

## Structure
/Offshore.UI   → React app (port 5173)
/Offshore.Api  → ASP.NET Core API (port 5000)

## Conventions
- API REST : /api/v1/...
- Nommage C# : PascalCase
- Nommage TypeScript : camelCase
- Toujours typer explicitement en TypeScript (no `any`)
- Commentaires en français

## Règles importantes
- Ne jamais inventer de données météo — toujours appeler l'API Open-Meteo
- Le score est toujours entre 1.0 et 5.0
- Les ajustements de score sont par spot + pattern de conditions

## Modèle de données principal
- Users : id, email, clerk_id, notification_preferences
- Spots : id, name, latitude, longitude, break_type, orientations idéales
- UserSpots : favoris avec seuil de notification par utilisateur
- Conditions : cache météo par spot (refresh toutes les heures)
- Sessions : feedback utilisateur (score prédit vs réel)
- ScoreAdjustments : corrections apprises par spot + pattern conditions

## Ordre de développement (Sprints)
- Sprint 1 : Setup BDD + migrations EF Core + Auth Clerk + CRUD spots
- Sprint 2 : Intégration Open-Meteo + algorithme scoring + affichage conditions
- Sprint 3 : Feedback session + système d'apprentissage + ajustement scores
- Sprint 4 : Notifications email (Resend) + paramétrage alertes
- Sprint 5 : Vue 7 jours + PWA + notifs push

## Sprint en cours : Sprint 3
### Tâches
- [ ] Modèle Session + migration
- [ ] Modèle ScoreAdjustment + migration  
- [ ] SessionsController (POST/GET)
- [ ] LearningService
- [ ] ScoringService mis à jour avec ajustements