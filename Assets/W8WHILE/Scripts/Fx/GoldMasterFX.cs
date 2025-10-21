using System;
using UnityEngine;
public class GoldMasterFX : MonoBehaviour
{
    private ParticleSystem _particleSystem;
    private ParticleSystem.Particle[] allParticles;
    [SerializeField] private Vector2 targetPos;
    private float[] _timer;
    private float _timeBeforeGoing = 2f;
    private float _speed = 5f;
    private int _alreadyEnd = 0;

    public PiecesType PiecesType;

    public event Action<GoldMasterFX, PiecesType> isEnd;
    private void Start()
    {
        _particleSystem = GetComponent<ParticleSystem>();
         allParticles = new ParticleSystem.Particle[_particleSystem.main.maxParticles];
        _timer = new float[allParticles.Length];
    }

    private void Update()
    {
        int count = _particleSystem.GetParticles(allParticles);
        for (int i = 0; i < count; i++)
        {
            _timer[i] += Time.deltaTime;
            if (_timer[i] <= _timeBeforeGoing)
            {
                continue;
            }
            Vector2 particlePos = transform.TransformPoint(allParticles[i].position);
            Vector2 dist = (targetPos - particlePos).normalized;
            allParticles[i].velocity = new Vector3(dist.x, dist.y, 0) * _speed;

            CheckOnEndMove(i, targetPos, particlePos);
        }
        _particleSystem.SetParticles(allParticles, count);
    }



    private void CheckOnEndMove(int indexParticle, Vector2 targetPos, Vector2 particlePos)
    {
        float dist = (targetPos - particlePos).magnitude;

        if (dist < 0.5f)
        {
            allParticles[indexParticle].startColor = new Color(1, 1, 1, 0);
            _alreadyEnd++;
            if (_alreadyEnd == allParticles.Length)
                GiveGold();
        }
    }

    private void GiveGold()
    {
        isEnd?.Invoke(this, PiecesType);
    }
}
