## Task 46 — git stash

### Commands
git stash
git stash list
git checkout main
git checkout level-3
git stash pop
git stash list

### Output — до pop
stash@{0}: WIP on level-3: abc1234 ...

### Output — после pop
(пусто)

### What I learned
git stash прячет незакоммиченные изменения в отдельное хранилище,
позволяя переключиться на другую ветку без коммита. git stash pop
возвращает изменения в рабочее дерево и удаляет запись из stash.
