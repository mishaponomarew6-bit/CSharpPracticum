\# Git notes



\## Task 15 — Basic git



\### Commands

```bash

mkdir git-basics-demo \&\& cd git-basics-demo

git init

\# ... коммиты в main ...

git checkout -b feature/git-basics

\# ... изменение README.md ...

git commit -am "feat: change readme in feature branch"

git checkout main

git merge feature/git-basics

\# ... моделирование конфликта ...

git merge feature/conflict-demo

\# разрешение конфликта вручную

git add README.md

git commit -m "merge: resolve conflict in README"

git log --graph --oneline --all

