# Cambiare il Branch Default da Main a Master

## Obiettivo
Rendere il branch `master` il branch di default del repository invece di `main`.

## Stato Attuale
- **Branch di default corrente**: `main`
- **Branch disponibili**: `main`, `master`, `copilot/make-master-default-branch`

## Istruzioni per Cambiare il Branch Default

### Metodo 1: Tramite GitHub Web UI (Raccomandato)

1. Vai al repository su GitHub: https://github.com/CiussiMatteo/Capolavoro
2. Clicca su **Settings** (Impostazioni) nella barra in alto
3. Nel menu laterale sinistro, clicca su **Branches**
4. Nella sezione **Default branch**, troverai il branch corrente (`main`)
5. Clicca sul pulsante con le due frecce (switch) accanto al nome del branch
6. Seleziona `master` dal menu a tendina
7. Clicca su **Update** per confermare
8. GitHub ti chiederà una conferma - clicca su **I understand, update the default branch**

### Metodo 2: Tramite GitHub CLI

Se hai installato GitHub CLI (`gh`), puoi eseguire:

```bash
gh repo edit CiussiMatteo/Capolavoro --default-branch master
```

### Metodo 3: Tramite GitHub REST API

Puoi usare l'API di GitHub con un token di accesso personale:

```bash
curl -X PATCH \
  -H "Accept: application/vnd.github+json" \
  -H "Authorization: Bearer YOUR_TOKEN" \
  https://api.github.com/repos/CiussiMatteo/Capolavoro \
  -d '{"default_branch":"master"}'
```

## Considerazioni Importanti

### Dopo il Cambio
Una volta cambiato il branch di default:

1. **Per i nuovi clone**: `git clone` scaricherà automaticamente il branch `master`
2. **Per i repository esistenti**: Gli sviluppatori dovranno aggiornare manualmente:
   ```bash
   git fetch origin
   git checkout master
   git branch -u origin/master master
   ```
3. **Pull Requests**: Le nuove PR useranno `master` come branch di destinazione di default
4. **GitHub Actions**: Se hai workflow configurati per il branch di default, continueranno a funzionare

### Sincronizzazione Main e Master
Se vuoi mantenere entrambi i branch sincronizzati, considera:

```bash
# Sincronizzare master con main
git checkout master
git merge main
git push origin master

# O viceversa
git checkout main
git merge master
git push origin main
```

## Verifica

Dopo aver cambiato il branch di default, verifica che:
- [ ] Il badge del branch di default su GitHub mostri `master`
- [ ] Un nuovo clone del repository scarichi il branch `master`
- [ ] Le nuove Pull Request usino `master` come base di default

## Note
Questa operazione richiede i permessi di amministratore del repository e può essere eseguita solo dal proprietario del repository o da un collaboratore con accesso amministrativo.
