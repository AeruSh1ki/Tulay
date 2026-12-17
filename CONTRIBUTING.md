# Working on TULAY

Keep `main` playable. Start each task from current main on a separate
`feature/<task>` branch. Use `chore/<task>` for repository maintenance.
Open a pull request and merge only after the affected route passes a
playtest in Unity 6000.0.60f1. Record what you tested in the pull request.

```sh
git switch main
git pull --ff-only origin main
git lfs pull
git switch -c feature/bridge-lighting
```

## Before each commit

- [ ] Finish one independently reviewable change. Split unrelated fixes.
- [ ] Check the Unity Console and play through the affected interaction.
- [ ] Review `git status --short`. Include matching Unity `.meta` changes.
- [ ] Stage specific paths. Use `git add -p` for separate text edits.
- [ ] Check `git diff --cached --stat`, `git diff --cached --check` and `git lfs status`.
- [ ] Keep generated builds, caches and distribution ZIPs out of commits.
- [ ] Commit with a short action and purpose, then push the task branch.

```sh
git commit -m "Adjust bridge lights for the night crossing"
git push -u origin HEAD
```

## Chapter milestones

After merging and testing the entire chapter from a clean checkout, tag
the tested main commit. Use `v0.1-ch1`, `v0.2-ch2` and so on. Publish
downloadable builds as GitHub Release assets. Keep published tags fixed.

```sh
git switch main
git pull --ff-only origin main
git lfs pull
# Playtest this commit before tagging.
git tag -a v0.1-ch1 -m "Chapter 1 playable milestone" HEAD
git push origin refs/tags/v0.1-ch1
```
