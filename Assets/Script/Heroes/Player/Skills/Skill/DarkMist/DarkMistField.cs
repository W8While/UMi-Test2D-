using Heroes;
using System.Collections;
using UnityEngine;

namespace Skill
{
    public class DarkMistField : MonoBehaviour
    {
        private DarkMistData _darkMistData;

        public void Init(DarkMistData darkMistData)
        {
            _darkMistData = darkMistData;
            StartCoroutine(EndWorking(_darkMistData.Duraction));
        }

        private void FixedUpdate()
        {
            if (gameObject.activeSelf && _darkMistData != null)
            {
                Collider2D[] cols = Physics2D.OverlapCircleAll(transform.position, _darkMistData.Radius);
                foreach (Collider2D col in cols)
                    if (col.TryGetComponent<HeroesSkillTrigger>(out HeroesSkillTrigger heroesSkillTrigger))
                        heroesSkillTrigger.GetComponent<MoveTrigger>().OnDisableMove();
            }
        }

        private void DestroyObj()
        {
            gameObject.SetActive(false);
            Destroy(gameObject, 1f);
        }

        private IEnumerator EndWorking(float time)
        {
            yield return new WaitForSeconds(time);
            DestroyObj();
            Collider2D[] cols = Physics2D.OverlapCircleAll(transform.position, _darkMistData.Radius);
            foreach (Collider2D col in cols)
                if (col.TryGetComponent<HeroesSkillTrigger>(out HeroesSkillTrigger heroesSkillTrigger))
                    heroesSkillTrigger.GetComponent<MoveTrigger>().OnEnableMove();
            yield break;
        }
    }
}
