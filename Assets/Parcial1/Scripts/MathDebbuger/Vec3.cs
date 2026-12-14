using System;
using UnityEngine;

namespace MathDebbuger
{
    [System.Serializable]
    //Mi version del Vector3 de Unity, es un struct asi que se copia por valor igual que el original
    public struct Vec3 : IEquatable<Vec3>
    {
        #region Variables
        
        public float x;
        public float y;
        public float z;
        
        public float sqrMagnitude
        {
            get { return x * x + y * y + z * z; }
        }
        
        public Vector3 normalized
        {
            get { return new Vec3(x / this.magnitude, y / this.magnitude, z / this.magnitude); }
        }

        public float magnitude
        {
            //Es la raiz del largo al cuadrado
            get { return Mathf.Sqrt(this.sqrMagnitude); }
        }

        #endregion

        #region constants
        
        public const float epsilon = 1e-05f;

        #endregion

        #region Default Values

        //Vectores que ya vienen armados, igual que los de Unity
        public static Vec3 Zero
        {
            get { return new Vec3(0.0f, 0.0f, 0.0f); }
        }

        public static Vec3 One
        {
            get { return new Vec3(1.0f, 1.0f, 1.0f); }
        }

        public static Vec3 Forward
        {
            get { return new Vec3(0.0f, 0.0f, 1.0f); }
        }

        public static Vec3 Back
        {
            get { return new Vec3(0.0f, 0.0f, -1.0f); }
        }

        public static Vec3 Right
        {
            get { return new Vec3(1.0f, 0.0f, 0.0f); }
        }

        public static Vec3 Left
        {
            get { return new Vec3(-1.0f, 0.0f, 0.0f); }
        }

        public static Vec3 Up
        {
            get { return new Vec3(0.0f, 1.0f, 0.0f); }
        }

        public static Vec3 Down
        {
            get { return new Vec3(0.0f, -1.0f, 0.0f); }
        }

        //Vectores con todo infinito, sirven para arrancar a buscar un minimo o un maximo
        public static Vec3 PositiveInfinity
        {
            get { return new Vec3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity); }
        }

        public static Vec3 NegativeInfinity
        {
            get { return new Vec3(float.NegativeInfinity, float.NegativeInfinity, float.NegativeInfinity); }
        }

        #endregion

        #region Constructors
        
        public Vec3(float x, float y)
        {
            this.x = x;
            this.y = y;
            this.z = 0.0f;
        }
        
        public Vec3(float x, float y, float z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }
        
        public Vec3(Vec3 v3)
        {
            this.x = v3.x;
            this.y = v3.y;
            this.z = v3.z;
        }
        
        public Vec3(Vector3 v3)
        {
            this.x = v3.x;
            this.y = v3.y;
            this.z = v3.z;
        }
        
        public Vec3(Vector2 v2)
        {
            this.x = v2.x;
            this.y = v2.y;
            this.z = 0.0f;
        }

        #endregion

        #region Operators
        
        public static bool operator ==(Vec3 left, Vec3 right)
        {
            float diff_x = left.x - right.x;
            float diff_y = left.y - right.y;
            float diff_z = left.z - right.z;

            //Calculo la distancia al cuadrado entre los dos
            float sqrmag = diff_x * diff_x + diff_y * diff_y + diff_z * diff_z;

            //Si estan mas cerca que el margen de error los tomo como iguales
            return sqrmag < epsilon * epsilon;
        }

        public static bool operator !=(Vec3 left, Vec3 right)
        {
            return !(left == right);
        }

        public static Vec3 operator +(Vec3 leftV3, Vec3 rightV3)
        {
            return new Vec3(leftV3.x + rightV3.x, leftV3.y + rightV3.y, leftV3.z + rightV3.z);
        }

        public static Vec3 operator -(Vec3 leftV3, Vec3 rightV3)
        {
            return new Vec3(leftV3.x - rightV3.x, leftV3.y - rightV3.y, leftV3.z - rightV3.z);
        }

        public static Vec3 operator -(Vec3 v3)
        {
            return new Vec3(-v3.x, -v3.y, -v3.z);
        }

        public static Vec3 operator *(Vec3 v3, float scalar)
        {
            return new Vec3(v3.x * scalar, v3.y * scalar, v3.z * scalar);
        }

        public static Vec3 operator *(float scalar, Vec3 v3)
        {
            return new Vec3(v3.x * scalar, v3.y * scalar, v3.z * scalar);
        }

        public static Vec3 operator /(Vec3 v3, float scalar)
        {
            return new Vec3(v3.x / scalar, v3.y / scalar, v3.z / scalar);
        }

        public static implicit operator Vector3(Vec3 v3)
        {
            return new Vector3(v3.x, v3.y, v3.z);
        }

        public static implicit operator Vector2(Vec3 v2)
        {
            return new Vector3(v2.x, v2.y);
        }

        #endregion

        #region Functions
        
        public override string ToString()
        {
            return "X = " + x.ToString() + "   Y = " + y.ToString() + "   Z = " + z.ToString();
        }

        //Me devuelve el angulo en grados entre dos vectores
        public static float Angle(Vec3 from, Vec3 to)
        {
            //Calculo el producto punto y el largo de cada vector
            float dotProduct = Vec3.Dot(from, to);
            float magnitudeA = from.magnitude;
            float magnitudeB = to.magnitude;

            //Si alguno de los dos mide 0 no hay angulo, devuelvo 0 para no dividir por cero
            if (magnitudeA * magnitudeB < epsilon)
            {
                return 0f;
            }

            //Despejo el coseno: dot = |a| * |b| * cos, entonces cos = dot / (|a| * |b|)
            //Lo limito entre -1 y 1 porque por redondeo puede pasarse un poquito y el Acos daria NaN
            float cosAngle = Mathf.Clamp(dotProduct / (magnitudeA * magnitudeB), -1f, 1f);

            //Con el arcocoseno saco el angulo (en radianes)
            float angle = Mathf.Acos(cosAngle);


            //Lo paso a grados
            float angleDegrees = angle * Mathf.Rad2Deg;

            return angleDegrees;
        }

        //Limita el largo del vector a maxLength
        public static Vec3 ClampMagnitude(Vec3 vector, float maxLength)
        {
            if (vector.sqrMagnitude > maxLength * maxLength)
            {
                return Normalize(vector) * maxLength;
            }
            
            return vector;
        }

        public static float Magnitude(Vec3 vector)
        {
            return vector.magnitude;
        }

        //Producto cruz: me devuelve un vector perpendicular a los dos (sirve para sacar normales)
        public static Vec3 Cross(Vec3 a, Vec3 b)
        {
            return new Vec3(
                a.y * b.z - a.z * b.y,
                a.z * b.x - a.x * b.z,
                a.x * b.y - a.y * b.x);
        }

        public static float Distance(Vec3 a, Vec3 b)
        {
            return (a - b).magnitude;
        }

        //Producto punto: multiplico componente a componente y sumo
        public static float Dot(Vec3 a, Vec3 b)
        {
            return a.x * b.x + a.y * b.y + a.z * b.z;
        }

        public static float Dot(Vec3 a, Vector3 b)
        {
            return a.x * b.x + a.y * b.y + a.z * b.z;
        }

        public static Vec3 Lerp(Vec3 a, Vec3 b, float t)
        {
            //Limito t entre 0 y 1 para que no se pase
            t = Mathf.Clamp01(t);

            //Arranco en a y camino una parte (t) del vector que va de a hasta b
            Vec3 interpolatePosition = a + (b - a) * t;

            return interpolatePosition;
        }

        public static Vec3 LerpUnclamped(Vec3 a, Vec3 b, float t)
        {
            Vec3 interpolatePosition = a + (b - a) * t;

            return interpolatePosition;
        }

        public static Vec3 Max(Vec3 a, Vec3 b)
        {
            return new Vec3(
                a.x > b.x ? a.x : b.x,
                a.y > b.y ? a.y : b.y,
                a.z > b.z ? a.z : b.z
            );
        }

        public static Vec3 Min(Vec3 a, Vec3 b)
        {
            return new Vec3(
                a.x < b.x ? a.x : b.x,
                a.y < b.y ? a.y : b.y,
                a.z < b.z ? a.z : b.z
            );
        }

        public static float SqrMagnitude(Vec3 vector)
        {
            return vector.sqrMagnitude;
        }

        public static Vec3 Project(Vec3 vector, Vec3 onNormal)
        {
            //Si onNormal es casi cero no hay direccion para proyectar, devuelvo cero
            if (SqrMagnitude(onNormal) < Mathf.Epsilon)
                return Vec3.Zero;

            //Con el producto punto veo cuanto del vector va en la direccion de onNormal
            float dot = Vec3.Dot(vector, onNormal);

            //Multiplico onNormal por eso y divido por su largo al cuadrado para que no importe su tamaño
            var project = onNormal * dot / SqrMagnitude(onNormal);

            return project;
        }

        public static Vec3 Reflect(Vec3 inDirection, Vec3 inNormal)
        {
            //Veo cuanto de la direccion va contra la normal
            float dotProduct = Vec3.Dot(inDirection, inNormal);
            
            //Le resto dos veces esa parte: una para frenarla y otra para que salga para el otro lado
            Vec3 reflection = inDirection - 2f * dotProduct * inNormal;
            
            return reflection;
        }

        public void Set(float newX, float newY, float newZ)
        {
            this.x = newX;
            this.y = newY;
            this.z = newZ;
        }

        public void Scale(Vec3 scale)
        {
            this.x *= scale.x;
            this.y *= scale.y;
            this.z *= scale.z;
        }

        #endregion

        #region Internals

        //Compara con cualquier objeto, si no es un Vec3 ya es distinto
        public override bool Equals(object other)
        {
            if (!(other is Vec3)) return false;
            return Equals((Vec3)other);
        }

        //Igualdad exacta, la necesita IEquatable
        public bool Equals(Vec3 other)
        {
            return x == other.x && y == other.y && z == other.z;
        }

        //Mezcla las componentes para poder usar el Vec3 en diccionarios
        public override int GetHashCode()
        {
            return x.GetHashCode() ^ (y.GetHashCode() << 2) ^ (z.GetHashCode() >> 2);
        }

        #endregion

        public static Vec3 Normalize(Vec3 vector)
        {
            float magnitude = vector.magnitude;

            //Si el vector mide 0 no tiene direccion, devuelvo cero para no dividir por cero
            if (magnitude < epsilon)
            {
                return Zero;
            }

            return vector / magnitude;
        }

    }
}