# ToodleDo CLI

A command-line tool that manages and backs up the tasks a person keeps in
Toodledo, run by hand, on a schedule, or by AI agents.

## Language

### Toodledo side

**Account**:
A person's Toodledo account, whose data the tool reads and changes.
_Avoid_: profile, user

**Task**:
A to-do item in an **Account**, either open or completed.
_Avoid_: todo, item, entry

**Folder**, **Context**, **Goal**, **Location**:
Named records in an **Account** that a **Task** can refer to, one of each
kind at most.
_Avoid_: category, tag, project

**Toodledo App**:
The app registration a person creates in their own **Account**, which gives
them the client ID and secret the tool uses to reach that **Account**.
_Avoid_: application, client, integration

### Tool side

**Login**:
The interactive step in which a person grants the tool access to their
**Account** through their **Toodledo App**.
_Avoid_: auth, sign-in, connect

**Backup**:
A self-contained file holding every **Task**, with all its fields, and every
**Folder**, **Context**, **Goal** and **Location** of an **Account** at one
moment.
_Avoid_: export, dump, snapshot

**Restore**:
Putting the content of a **Backup** back into an **Account**.
_Avoid_: import, recover

**Round Trip**:
The proof that **Restore** works: a **Backup** is restored into an empty
**Account**, backed up again, and both **Backups** match once the fields
Toodledo assigns itself are set aside.
_Avoid_: restore test, roundtrip
