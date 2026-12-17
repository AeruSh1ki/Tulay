# Chapter 2 status

Audited from `feature/chapter2-complete` at main commit `6f4453c`.

## Current beats

| Step | Beat | Status |
|---:|---|---|
| 0 | Read Lolo's note; 2:17 instruction to fetch Atan | Built |
| 1 | Leave grandparents' house; go to Boby's posting | Built |
| 2 | Names erased from the posting; Johann/Nine point Mark to the biladan | Built |
| 3 | Nine appears; knocks; Lolo's key clue; golden boat appears | Built |
| 4 | Board the golden boat; enter the cabin | Built |
| 5 | Read passenger ledger; reveal Nine/Atan/Mark entries | Built |
| 6 | Reveal Johann as “Naiwan”; hand the ledger to Nine | Built |
| 7 | Lolo sends Mark home to tell Lola about the coffee | Built |
| 8 | Enter Bebe's house and approach the table | Built |
| 9 | Time-slip dialogue: Atan, younger Mark, and “Kaninang umaga lang kita sinundo” | Built |
| 10 | Lolo asks for Mark's full name; fade to the existing ending screen | Built |

## Objective order

1. Lumabas ng bahay
2. Tingnan ang paskil sa tindahan
3. Umakyat sa biladan ng palay
4. Sumakay sa gintong bangka
5. Basahin ang talaan ng mga pasahero
6. Tingnan ang huling pangalan
7. Iabot kay Nine ang talaan
8. Pumunta sa bahay ni Tita Bebe
9. Lumapit sa hapag
10. Pigilan siyang sumagot

## Checkpoints

The v3 save persists one Chapter 2 completion flag. Chapter 2 starts from the beginning every time; Chapter 1's checkpoint is intentionally left unchanged. Mid-chapter resume is deliberately not implemented.

## Current ending

Step 10 sets `chapterTwoEnded=true`, persists `chapterTwoCompleted=true`, unlocks movement, and clears the fade. The existing `Wakas ng Kabanata II` screen and `BUMALIK SA PAMAGAT` button remain the ending flow.

## Missing work

- A full mid-chapter resume would require per-step player position, interior/exterior scene, props, actors, and objective target for all 10 steps; it is intentionally deferred.
- Optional Chapter 3 hook wording remains a design choice and is not committed.
