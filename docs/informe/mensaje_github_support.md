# Mensaje para GitHub Support (purgar los datos personales de las vistas en caché y de los PR)

**Quién lo envía:** Alan Gutiérrez (`@AlanDaniel-arch`), dueño del repositorio.
**Dónde:** <https://support.github.com/contact> → *Account, security, and billing* → *Removing sensitive data* (o el formulario «Sensitive data removal» que ofrezca la página).
**Por qué hace falta:** después de reescribir el historial (05/12/2026), las ramas y los tags ya no contienen los datos. Pero los Pull Requests cerrados conservan referencias de solo lectura (`refs/pull/N/head`) a los commits viejos, y GitHub guarda vistas en caché de esos commits. Esas referencias no se pueden borrar con `git`: solo las puede eliminar GitHub Support.

> ⚠️ **No escribas el teléfono ni el correo en el mensaje.** Basta con los SHA de los commits afectados.

---

**Subject:** Sensitive data removal request — remove cached views and pull request references (AlanDaniel-arch/UG-CSO-GrupoD-Construccion-de-Software)

Hello GitHub Support,

I am the owner of the public repository **AlanDaniel-arch/UG-CSO-GrupoD-Construccion-de-Software**. A team member's personal phone number and personal e-mail address were committed to this repository in November 2026. On 2026-12-05 we rewrote the whole history with `git filter-repo` and force-pushed the cleaned branches (`main` and `jefferson/u1-s6-tolerancia-fallos`). The current branches and tags no longer contain the data.

However, the data is still reachable through the read-only pull request references and GitHub's cached views of the old commits. Could you please:

1. Remove the cached views of the old commits listed below and of every commit that is only reachable from the old history.
2. Dereference or remove the pull request refs `refs/pull/N/head` (and `refs/pull/N/merge`, if any) of the closed pull requests **#1–#12 and #35–#39**, which point to the pre-rewrite history.
3. Run garbage collection on the repository so the unreachable objects are deleted.

Commits (pre-rewrite SHAs) that introduced or still contained the data:

- `c0903f98d9d13514cc59cd50ecabe13ffe53b6d7` (2026-11-25)
- `4ab73a1186772a312c851f54e01443da568b0aa3` (2026-11-25, head of pull request #2)
- `7a42032f84b0e8cae55f9b9f704e0ba2c4e7a1d0` (2026-11-25, a .docx with a screenshot showing the data)
- `0d2e193a310bdcc3a52f1f7fe8c898d90d1937cb` (2026-12-03, the PDF export of that .docx; head of pull request #10)
- `9291b8d4045cae3e6633dbc1805020ccb2b3e3a0` (2026-12-03)

Pre-rewrite `main` was `9c28293`; the rewritten `main` is `caa94c7`. No forks of the repository exist that we know of.

Thank you,
Alan Gutiérrez (@AlanDaniel-arch)

---

**Después de que GitHub responda:** comprueba que <https://github.com/AlanDaniel-arch/UG-CSO-GrupoD-Construccion-de-Software/commit/c0903f98d9d13514cc59cd50ecabe13ffe53b6d7> ya no se abre (debe dar 404) y anota la fecha en tu issue de verificación (#15).
