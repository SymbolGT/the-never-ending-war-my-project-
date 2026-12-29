//////////////////////////////////////////
//
// NOTE: This is *not* a valid shader file
//
///////////////////////////////////////////
Shader "Retro/Meat" {
Properties {

_MainTex ("Texture", 2D) = "white" { }

_BumpMap ("Bumps", 2D) = "bump" { }

_FilmTex ("Blood Film", 2D) = "black" { }

_Wet ("Wet", Range(0, 1)) = 0.0

_Push ("Push", Range(0, 1)) = 1.0

_Fade ("Fade", Range(0, 1)) = 1.0

}
SubShader {
 Tags { "QUEUE" = "Geometry" "RenderType" = "Opaque" }
 Pass {
  Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Opaque" "SHADOWSUPPORT" = "true" }
  GpuProgramID 62738
Program "vp" {
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
mediump vec4 u_xlat16_2;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
float u_xlat5;
float u_xlat15;
bool u_xlatb15;
float u_xlat16;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat5 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat5;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyw = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat0.xyw;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat15 = max(abs(u_xlat1.z), 0.25);
    u_xlat15 = u_xlat15 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat15);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat15) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb15 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb15)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD6.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat0 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat0;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat16 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat16 = inversesqrt(u_xlat16);
    u_xlat1.xyz = vec3(u_xlat16) * u_xlat1.xyz;
    u_xlat2.x = dot(u_xlat1.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
    u_xlat2.xyz = u_xlat2.xxx * _LightColor0.xyz;
    vs_TEXCOORD1.xyz = u_xlat2.xyz;
    u_xlat16_3.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_3.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_3.x);
    u_xlat16_2 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_2);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_2);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_2);
    u_xlat16_3.xyz = unity_SHC.xyz * u_xlat16_3.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_4.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_4.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_4.z = dot(unity_SHAb, u_xlat1);
    vs_TEXCOORD7.xyz = u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat16_3.xyz + u_xlat16_4.xyz;
    u_xlat0.y = u_xlat0.y * _ProjectionParams.x;
    u_xlat1.xzw = u_xlat0.xwy * vec3(0.5, 0.5, 0.5);
    vs_TEXCOORD3.zw = u_xlat0.zw;
    vs_TEXCOORD3.xy = u_xlat1.zz + u_xlat1.xw;
    vs_TEXCOORD8 = in_COLOR0.x;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
in highp  vec2 vs_TEXCOORD0;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
vec2 u_xlat14;
float u_xlat15;
mediump float u_xlat16_24;
vec2 u_xlat26;
ivec2 u_xlati26;
bvec2 u_xlatb26;
vec2 u_xlat30;
float u_xlat33;
mediump float u_xlat16_34;
float u_xlat36;
bool u_xlatb36;
float u_xlat37;
float u_xlat38;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat0.xyz = vec3(u_xlat33) * u_xlat0.xyz;
    u_xlat33 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat3.xyz = vec3(u_xlat33) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat33) + _WorldSpaceLightPos0.xyz;
    u_xlat33 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat4.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat33 = clamp(u_xlat33, 0.0, 1.0);
    u_xlat33 = log2(u_xlat33);
    u_xlat33 = u_xlat33 * 10.0;
    u_xlat33 = exp2(u_xlat33);
    u_xlat33 = u_xlat33 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat36 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat36 * u_xlat36;
    u_xlat36 = u_xlat36 * u_xlat4.x;
    u_xlat36 = u_xlat36 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_34 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_34 = min(u_xlat16_34, 1.0);
        u_xlat16_34 = (-u_xlat16_34) + 1.0;
        u_xlat16_24 = sqrt(u_xlat16_34);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat15 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat15;
        u_xlat15 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat37 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat5.xyz = vec3(u_xlat37) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat30.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat30.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat30.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat37 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat38 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat37 = max(u_xlat37, u_xlat38);
        u_xlat37 = max(u_xlat37, 9.99999996e-13);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat37) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_24) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat15) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat15 = u_xlat15 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat15) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat15 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat5.xy = vec2(u_xlat15) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat15) + u_xlat3.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = vec3(u_xlat15) * u_xlat6.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat38 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat38 = inversesqrt(u_xlat38);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat38) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat14.x = log2(u_xlat15);
        u_xlat14.xy = u_xlat14.xx * vec2(260.0, 40.0);
        u_xlat14.xy = exp2(u_xlat14.xy);
        u_xlat14.xy = u_xlat14.xy * vec2(0.899999976, 0.0900000036);
        u_xlat14.x = u_xlat14.y + u_xlat14.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat14.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat14.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat14.x = max(u_xlat14.x, 0.0299999993);
        u_xlat14.x = min(u_xlat14.x, 0.800000012);
        u_xlat3.x = u_xlat14.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = _LightColor0.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_10.xyz;
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat36 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat36);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb36 = _Fade<0.999000013;
    if(u_xlatb36){
        u_xlat26.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat26.xyxx, (-u_xlat26.xyxx)).xy;
        u_xlat26.xy = fract(u_xlat26.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat26;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat26.x : (-u_xlat26.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat26.y : (-u_xlat26.y);
            u_xlat26 = hlslcc_movcTemp;
        }
        u_xlat26.xy = u_xlat26.xy * vec2(4.0, 4.0);
        u_xlati26.xy = ivec2(u_xlat26.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati26.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati26.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati26.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = (-u_xlat36) * 0.0625 + _Fade;
        u_xlatb36 = u_xlat36<0.0;
        if(u_xlatb36){discard;}
    }
    u_xlatb36 = 1.0<_RetroColorLevels;
    if(u_xlatb36){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb26.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb26.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb26.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = u_xlat36 * 0.0625 + -0.5;
        u_xlat36 = u_xlat36 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat36);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" }
"// 11399 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec3 u_xlat16_3;
mediump vec4 u_xlat16_4;
mediump vec3 u_xlat16_5;
vec4 u_xlat6;
float u_xlat7;
float u_xlat21;
int u_xlati21;
uint u_xlatu21;
bool u_xlatb21;
float u_xlat22;
mediump float u_xlat16_24;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat7 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat7;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyw = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat0.xyw;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    if(u_xlatb21){
        u_xlati21 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati21 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati21].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati21 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati21 + 3)].xyz;
        u_xlat22 = max(abs(u_xlat1.z), 0.25);
        u_xlat22 = u_xlat22 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat22);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat22) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati21 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati21].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati21 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati21 + 3)].xyz;
    }
    u_xlati21 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati21 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati21] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati21 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati21 + 3)];
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat21 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat21 = inversesqrt(u_xlat21);
    u_xlat2.xyz = vec3(u_xlat21) * u_xlat2.xyz;
    u_xlatu21 = gl_ViewID_OVR;
    vs_TEXCOORD6.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu21)].xyz;
    u_xlat0.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.xyz = u_xlat0.xxx * _LightColor0.xyz;
    u_xlat2.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat2);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat2);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat2);
    u_xlat16_4 = u_xlat2.yzzx * u_xlat2.xyzz;
    u_xlat16_5.x = dot(unity_SHBr, u_xlat16_4);
    u_xlat16_5.y = dot(unity_SHBg, u_xlat16_4);
    u_xlat16_5.z = dot(unity_SHBb, u_xlat16_4);
    u_xlat16_24 = u_xlat2.y * u_xlat2.y;
    u_xlat16_24 = u_xlat2.x * u_xlat2.x + (-u_xlat16_24);
    u_xlat16_4.xyz = unity_SHC.xyz * vec3(u_xlat16_24) + u_xlat16_5.xyz;
    vs_TEXCOORD2.xyz = u_xlat16_3.xyz + u_xlat16_4.xyz;
    u_xlat6.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat21 = u_xlat1.y * _ProjectionParams.x;
    u_xlat6.w = u_xlat21 * 0.5;
    vs_TEXCOORD3.xy = u_xlat6.zz + u_xlat6.xw;
    gl_Position = u_xlat1;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    vs_TEXCOORD3.zw = u_xlat1.zw;
    vs_TEXCOORD7.xyz = u_xlat2.xyz;
    vs_TEXCOORD8 = in_COLOR0.x;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
in highp  vec2 vs_TEXCOORD0;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
vec2 u_xlat14;
float u_xlat15;
mediump float u_xlat16_24;
vec2 u_xlat26;
ivec2 u_xlati26;
bvec2 u_xlatb26;
vec2 u_xlat30;
float u_xlat33;
mediump float u_xlat16_34;
float u_xlat36;
bool u_xlatb36;
float u_xlat37;
float u_xlat38;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat0.xyz = vec3(u_xlat33) * u_xlat0.xyz;
    u_xlat33 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat3.xyz = vec3(u_xlat33) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat33) + _WorldSpaceLightPos0.xyz;
    u_xlat33 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat4.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat33 = clamp(u_xlat33, 0.0, 1.0);
    u_xlat33 = log2(u_xlat33);
    u_xlat33 = u_xlat33 * 10.0;
    u_xlat33 = exp2(u_xlat33);
    u_xlat33 = u_xlat33 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat36 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat36 * u_xlat36;
    u_xlat36 = u_xlat36 * u_xlat4.x;
    u_xlat36 = u_xlat36 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_34 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_34 = min(u_xlat16_34, 1.0);
        u_xlat16_34 = (-u_xlat16_34) + 1.0;
        u_xlat16_24 = sqrt(u_xlat16_34);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat15 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat15;
        u_xlat15 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat37 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat5.xyz = vec3(u_xlat37) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat30.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat30.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat30.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat37 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat38 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat37 = max(u_xlat37, u_xlat38);
        u_xlat37 = max(u_xlat37, 9.99999996e-13);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat37) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_24) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat15) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat15 = u_xlat15 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat15) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat15 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat5.xy = vec2(u_xlat15) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat15) + u_xlat3.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = vec3(u_xlat15) * u_xlat6.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat38 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat38 = inversesqrt(u_xlat38);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat38) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat14.x = log2(u_xlat15);
        u_xlat14.xy = u_xlat14.xx * vec2(260.0, 40.0);
        u_xlat14.xy = exp2(u_xlat14.xy);
        u_xlat14.xy = u_xlat14.xy * vec2(0.899999976, 0.0900000036);
        u_xlat14.x = u_xlat14.y + u_xlat14.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat14.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat14.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat14.x = max(u_xlat14.x, 0.0299999993);
        u_xlat14.x = min(u_xlat14.x, 0.800000012);
        u_xlat3.x = u_xlat14.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = _LightColor0.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_10.xyz;
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat36 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat36);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb36 = _Fade<0.999000013;
    if(u_xlatb36){
        u_xlat26.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat26.xyxx, (-u_xlat26.xyxx)).xy;
        u_xlat26.xy = fract(u_xlat26.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat26;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat26.x : (-u_xlat26.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat26.y : (-u_xlat26.y);
            u_xlat26 = hlslcc_movcTemp;
        }
        u_xlat26.xy = u_xlat26.xy * vec2(4.0, 4.0);
        u_xlati26.xy = ivec2(u_xlat26.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati26.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati26.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati26.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = (-u_xlat36) * 0.0625 + _Fade;
        u_xlatb36 = u_xlat36<0.0;
        if(u_xlatb36){discard;}
    }
    u_xlatb36 = 1.0<_RetroColorLevels;
    if(u_xlatb36){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb26.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb26.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb26.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = u_xlat36 * 0.0625 + -0.5;
        u_xlat36 = u_xlat36 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat36);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "STEREO_MULTIVIEW_ON" }
"// 11730 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
mediump vec4 u_xlat16_2;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
float u_xlat5;
float u_xlat15;
bool u_xlatb15;
float u_xlat16;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat5 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat5;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyw = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat0.xyw;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat15 = max(abs(u_xlat1.z), 0.25);
    u_xlat15 = u_xlat15 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat15);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat15) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb15 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb15)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD6.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat0 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat0;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat16 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat16 = inversesqrt(u_xlat16);
    u_xlat1.xyz = vec3(u_xlat16) * u_xlat1.xyz;
    u_xlat2.x = dot(u_xlat1.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
    u_xlat2.xyz = u_xlat2.xxx * _LightColor0.xyz;
    vs_TEXCOORD1.xyz = u_xlat2.xyz;
    u_xlat16_3.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_3.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_3.x);
    u_xlat16_2 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_2);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_2);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_2);
    u_xlat16_3.xyz = unity_SHC.xyz * u_xlat16_3.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_4.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_4.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_4.z = dot(unity_SHAb, u_xlat1);
    vs_TEXCOORD7.xyz = u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat16_3.xyz + u_xlat16_4.xyz;
    u_xlat0.y = u_xlat0.y * _ProjectionParams.x;
    u_xlat1.xzw = u_xlat0.xwy * vec3(0.5, 0.5, 0.5);
    vs_TEXCOORD3.zw = u_xlat0.zw;
    vs_TEXCOORD3.xy = u_xlat1.zz + u_xlat1.xw;
    vs_TEXCOORD8 = in_COLOR0.x;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
in highp  vec2 vs_TEXCOORD0;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
vec2 u_xlat14;
float u_xlat15;
mediump float u_xlat16_24;
vec2 u_xlat26;
ivec2 u_xlati26;
bvec2 u_xlatb26;
vec2 u_xlat30;
float u_xlat33;
mediump float u_xlat16_34;
float u_xlat36;
bool u_xlatb36;
float u_xlat37;
float u_xlat38;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat0.xyz = vec3(u_xlat33) * u_xlat0.xyz;
    u_xlat33 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat3.xyz = vec3(u_xlat33) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat33) + _WorldSpaceLightPos0.xyz;
    u_xlat33 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat4.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat33 = clamp(u_xlat33, 0.0, 1.0);
    u_xlat33 = log2(u_xlat33);
    u_xlat33 = u_xlat33 * 10.0;
    u_xlat33 = exp2(u_xlat33);
    u_xlat33 = u_xlat33 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat36 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat36 * u_xlat36;
    u_xlat36 = u_xlat36 * u_xlat4.x;
    u_xlat36 = u_xlat36 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_34 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_34 = min(u_xlat16_34, 1.0);
        u_xlat16_34 = (-u_xlat16_34) + 1.0;
        u_xlat16_24 = sqrt(u_xlat16_34);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat15 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat15;
        u_xlat15 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat37 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat5.xyz = vec3(u_xlat37) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat30.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat30.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat30.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat37 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat38 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat37 = max(u_xlat37, u_xlat38);
        u_xlat37 = max(u_xlat37, 9.99999996e-13);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat37) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_24) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat15) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat15 = u_xlat15 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat15) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat15 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat5.xy = vec2(u_xlat15) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat15) + u_xlat3.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = vec3(u_xlat15) * u_xlat6.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat38 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat38 = inversesqrt(u_xlat38);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat38) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat14.x = log2(u_xlat15);
        u_xlat14.xy = u_xlat14.xx * vec2(260.0, 40.0);
        u_xlat14.xy = exp2(u_xlat14.xy);
        u_xlat14.xy = u_xlat14.xy * vec2(0.899999976, 0.0900000036);
        u_xlat14.x = u_xlat14.y + u_xlat14.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat14.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat14.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat14.x = max(u_xlat14.x, 0.0299999993);
        u_xlat14.x = min(u_xlat14.x, 0.800000012);
        u_xlat3.x = u_xlat14.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = _LightColor0.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_10.xyz;
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat36 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat36);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb36 = _Fade<0.999000013;
    if(u_xlatb36){
        u_xlat26.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat26.xyxx, (-u_xlat26.xyxx)).xy;
        u_xlat26.xy = fract(u_xlat26.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat26;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat26.x : (-u_xlat26.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat26.y : (-u_xlat26.y);
            u_xlat26 = hlslcc_movcTemp;
        }
        u_xlat26.xy = u_xlat26.xy * vec2(4.0, 4.0);
        u_xlati26.xy = ivec2(u_xlat26.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati26.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati26.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati26.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = (-u_xlat36) * 0.0625 + _Fade;
        u_xlatb36 = u_xlat36<0.0;
        if(u_xlatb36){discard;}
    }
    u_xlatb36 = 1.0<_RetroColorLevels;
    if(u_xlatb36){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb26.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb26.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb26.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = u_xlat36 * 0.0625 + -0.5;
        u_xlat36 = u_xlat36 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat36);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" }
"// 11399 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec3 u_xlat16_3;
mediump vec4 u_xlat16_4;
mediump vec3 u_xlat16_5;
vec4 u_xlat6;
float u_xlat7;
float u_xlat21;
int u_xlati21;
uint u_xlatu21;
bool u_xlatb21;
float u_xlat22;
mediump float u_xlat16_24;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat7 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat7;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyw = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat0.xyw;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    if(u_xlatb21){
        u_xlati21 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati21 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati21].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati21 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati21 + 3)].xyz;
        u_xlat22 = max(abs(u_xlat1.z), 0.25);
        u_xlat22 = u_xlat22 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat22);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat22) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati21 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati21].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati21 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati21 + 3)].xyz;
    }
    u_xlati21 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati21 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati21] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati21 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati21 + 3)];
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat21 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat21 = inversesqrt(u_xlat21);
    u_xlat2.xyz = vec3(u_xlat21) * u_xlat2.xyz;
    u_xlatu21 = gl_ViewID_OVR;
    vs_TEXCOORD6.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu21)].xyz;
    u_xlat0.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.xyz = u_xlat0.xxx * _LightColor0.xyz;
    u_xlat2.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat2);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat2);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat2);
    u_xlat16_4 = u_xlat2.yzzx * u_xlat2.xyzz;
    u_xlat16_5.x = dot(unity_SHBr, u_xlat16_4);
    u_xlat16_5.y = dot(unity_SHBg, u_xlat16_4);
    u_xlat16_5.z = dot(unity_SHBb, u_xlat16_4);
    u_xlat16_24 = u_xlat2.y * u_xlat2.y;
    u_xlat16_24 = u_xlat2.x * u_xlat2.x + (-u_xlat16_24);
    u_xlat16_4.xyz = unity_SHC.xyz * vec3(u_xlat16_24) + u_xlat16_5.xyz;
    vs_TEXCOORD2.xyz = u_xlat16_3.xyz + u_xlat16_4.xyz;
    u_xlat6.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat21 = u_xlat1.y * _ProjectionParams.x;
    u_xlat6.w = u_xlat21 * 0.5;
    vs_TEXCOORD3.xy = u_xlat6.zz + u_xlat6.xw;
    gl_Position = u_xlat1;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    vs_TEXCOORD3.zw = u_xlat1.zw;
    vs_TEXCOORD7.xyz = u_xlat2.xyz;
    vs_TEXCOORD8 = in_COLOR0.x;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
in highp  vec2 vs_TEXCOORD0;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
vec2 u_xlat14;
float u_xlat15;
mediump float u_xlat16_24;
vec2 u_xlat26;
ivec2 u_xlati26;
bvec2 u_xlatb26;
vec2 u_xlat30;
float u_xlat33;
mediump float u_xlat16_34;
float u_xlat36;
bool u_xlatb36;
float u_xlat37;
float u_xlat38;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat0.xyz = vec3(u_xlat33) * u_xlat0.xyz;
    u_xlat33 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat3.xyz = vec3(u_xlat33) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat33) + _WorldSpaceLightPos0.xyz;
    u_xlat33 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat4.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat33 = clamp(u_xlat33, 0.0, 1.0);
    u_xlat33 = log2(u_xlat33);
    u_xlat33 = u_xlat33 * 10.0;
    u_xlat33 = exp2(u_xlat33);
    u_xlat33 = u_xlat33 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat36 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat36 * u_xlat36;
    u_xlat36 = u_xlat36 * u_xlat4.x;
    u_xlat36 = u_xlat36 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_34 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_34 = min(u_xlat16_34, 1.0);
        u_xlat16_34 = (-u_xlat16_34) + 1.0;
        u_xlat16_24 = sqrt(u_xlat16_34);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat15 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat15;
        u_xlat15 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat37 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat5.xyz = vec3(u_xlat37) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat30.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat30.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat30.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat37 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat38 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat37 = max(u_xlat37, u_xlat38);
        u_xlat37 = max(u_xlat37, 9.99999996e-13);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat37) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_24) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat15) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat15 = u_xlat15 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat15) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat15 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat5.xy = vec2(u_xlat15) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat15) + u_xlat3.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = vec3(u_xlat15) * u_xlat6.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat38 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat38 = inversesqrt(u_xlat38);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat38) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat14.x = log2(u_xlat15);
        u_xlat14.xy = u_xlat14.xx * vec2(260.0, 40.0);
        u_xlat14.xy = exp2(u_xlat14.xy);
        u_xlat14.xy = u_xlat14.xy * vec2(0.899999976, 0.0900000036);
        u_xlat14.x = u_xlat14.y + u_xlat14.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat14.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat14.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat14.x = max(u_xlat14.x, 0.0299999993);
        u_xlat14.x = min(u_xlat14.x, 0.800000012);
        u_xlat3.x = u_xlat14.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = _LightColor0.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_10.xyz;
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat36 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat36);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb36 = _Fade<0.999000013;
    if(u_xlatb36){
        u_xlat26.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat26.xyxx, (-u_xlat26.xyxx)).xy;
        u_xlat26.xy = fract(u_xlat26.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat26;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat26.x : (-u_xlat26.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat26.y : (-u_xlat26.y);
            u_xlat26 = hlslcc_movcTemp;
        }
        u_xlat26.xy = u_xlat26.xy * vec2(4.0, 4.0);
        u_xlati26.xy = ivec2(u_xlat26.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati26.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati26.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati26.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = (-u_xlat36) * 0.0625 + _Fade;
        u_xlatb36 = u_xlat36<0.0;
        if(u_xlatb36){discard;}
    }
    u_xlatb36 = 1.0<_RetroColorLevels;
    if(u_xlatb36){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb26.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb26.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb26.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = u_xlat36 * 0.0625 + -0.5;
        u_xlat36 = u_xlat36 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat36);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" }
"// 11730 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
mediump vec4 u_xlat16_2;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
float u_xlat5;
float u_xlat15;
bool u_xlatb15;
float u_xlat16;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat5 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat5;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyw = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat0.xyw;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat15 = max(abs(u_xlat1.z), 0.25);
    u_xlat15 = u_xlat15 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat15);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat15) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb15 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb15)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD6.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat0 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat0;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat16 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat16 = inversesqrt(u_xlat16);
    u_xlat1.xyz = vec3(u_xlat16) * u_xlat1.xyz;
    u_xlat2.x = dot(u_xlat1.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
    u_xlat2.xyz = u_xlat2.xxx * _LightColor0.xyz;
    vs_TEXCOORD1.xyz = u_xlat2.xyz;
    u_xlat16_3.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_3.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_3.x);
    u_xlat16_2 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_2);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_2);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_2);
    u_xlat16_3.xyz = unity_SHC.xyz * u_xlat16_3.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_4.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_4.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_4.z = dot(unity_SHAb, u_xlat1);
    vs_TEXCOORD7.xyz = u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat16_3.xyz + u_xlat16_4.xyz;
    u_xlat0.y = u_xlat0.y * _ProjectionParams.x;
    u_xlat1.xzw = u_xlat0.xwy * vec3(0.5, 0.5, 0.5);
    vs_TEXCOORD3.zw = u_xlat0.zw;
    vs_TEXCOORD3.xy = u_xlat1.zz + u_xlat1.xw;
    vs_TEXCOORD8 = in_COLOR0.x;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
in highp  vec2 vs_TEXCOORD0;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
vec2 u_xlat14;
float u_xlat15;
mediump float u_xlat16_24;
vec2 u_xlat26;
ivec2 u_xlati26;
bvec2 u_xlatb26;
vec2 u_xlat30;
float u_xlat33;
mediump float u_xlat16_34;
float u_xlat36;
bool u_xlatb36;
float u_xlat37;
float u_xlat38;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat0.xyz = vec3(u_xlat33) * u_xlat0.xyz;
    u_xlat33 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat3.xyz = vec3(u_xlat33) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat33) + _WorldSpaceLightPos0.xyz;
    u_xlat33 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat4.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat33 = clamp(u_xlat33, 0.0, 1.0);
    u_xlat33 = log2(u_xlat33);
    u_xlat33 = u_xlat33 * 10.0;
    u_xlat33 = exp2(u_xlat33);
    u_xlat33 = u_xlat33 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat36 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat36 * u_xlat36;
    u_xlat36 = u_xlat36 * u_xlat4.x;
    u_xlat36 = u_xlat36 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_34 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_34 = min(u_xlat16_34, 1.0);
        u_xlat16_34 = (-u_xlat16_34) + 1.0;
        u_xlat16_24 = sqrt(u_xlat16_34);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat15 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat15;
        u_xlat15 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat37 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat5.xyz = vec3(u_xlat37) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat30.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat30.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat30.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat37 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat38 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat37 = max(u_xlat37, u_xlat38);
        u_xlat37 = max(u_xlat37, 9.99999996e-13);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat37) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_24) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat15) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat15 = u_xlat15 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat15) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat15 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat5.xy = vec2(u_xlat15) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat15) + u_xlat3.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = vec3(u_xlat15) * u_xlat6.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat38 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat38 = inversesqrt(u_xlat38);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat38) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat14.x = log2(u_xlat15);
        u_xlat14.xy = u_xlat14.xx * vec2(260.0, 40.0);
        u_xlat14.xy = exp2(u_xlat14.xy);
        u_xlat14.xy = u_xlat14.xy * vec2(0.899999976, 0.0900000036);
        u_xlat14.x = u_xlat14.y + u_xlat14.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat14.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat14.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat14.x = max(u_xlat14.x, 0.0299999993);
        u_xlat14.x = min(u_xlat14.x, 0.800000012);
        u_xlat3.x = u_xlat14.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = _LightColor0.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_10.xyz;
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat36 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat36);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb36 = _Fade<0.999000013;
    if(u_xlatb36){
        u_xlat26.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat26.xyxx, (-u_xlat26.xyxx)).xy;
        u_xlat26.xy = fract(u_xlat26.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat26;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat26.x : (-u_xlat26.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat26.y : (-u_xlat26.y);
            u_xlat26 = hlslcc_movcTemp;
        }
        u_xlat26.xy = u_xlat26.xy * vec2(4.0, 4.0);
        u_xlati26.xy = ivec2(u_xlat26.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati26.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati26.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati26.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = (-u_xlat36) * 0.0625 + _Fade;
        u_xlatb36 = u_xlat36<0.0;
        if(u_xlatb36){discard;}
    }
    u_xlatb36 = 1.0<_RetroColorLevels;
    if(u_xlatb36){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb26.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb26.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb26.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = u_xlat36 * 0.0625 + -0.5;
        u_xlat36 = u_xlat36 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat36);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" }
"// 11399 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec3 u_xlat16_3;
mediump vec4 u_xlat16_4;
mediump vec3 u_xlat16_5;
vec4 u_xlat6;
float u_xlat7;
float u_xlat21;
int u_xlati21;
uint u_xlatu21;
bool u_xlatb21;
float u_xlat22;
mediump float u_xlat16_24;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat7 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat7;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyw = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat0.xyw;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    if(u_xlatb21){
        u_xlati21 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati21 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati21].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati21 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati21 + 3)].xyz;
        u_xlat22 = max(abs(u_xlat1.z), 0.25);
        u_xlat22 = u_xlat22 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat22);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat22) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati21 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati21].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati21 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati21 + 3)].xyz;
    }
    u_xlati21 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati21 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati21] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati21 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati21 + 3)];
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat21 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat21 = inversesqrt(u_xlat21);
    u_xlat2.xyz = vec3(u_xlat21) * u_xlat2.xyz;
    u_xlatu21 = gl_ViewID_OVR;
    vs_TEXCOORD6.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu21)].xyz;
    u_xlat0.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.xyz = u_xlat0.xxx * _LightColor0.xyz;
    u_xlat2.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat2);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat2);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat2);
    u_xlat16_4 = u_xlat2.yzzx * u_xlat2.xyzz;
    u_xlat16_5.x = dot(unity_SHBr, u_xlat16_4);
    u_xlat16_5.y = dot(unity_SHBg, u_xlat16_4);
    u_xlat16_5.z = dot(unity_SHBb, u_xlat16_4);
    u_xlat16_24 = u_xlat2.y * u_xlat2.y;
    u_xlat16_24 = u_xlat2.x * u_xlat2.x + (-u_xlat16_24);
    u_xlat16_4.xyz = unity_SHC.xyz * vec3(u_xlat16_24) + u_xlat16_5.xyz;
    vs_TEXCOORD2.xyz = u_xlat16_3.xyz + u_xlat16_4.xyz;
    u_xlat6.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat21 = u_xlat1.y * _ProjectionParams.x;
    u_xlat6.w = u_xlat21 * 0.5;
    vs_TEXCOORD3.xy = u_xlat6.zz + u_xlat6.xw;
    gl_Position = u_xlat1;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    vs_TEXCOORD3.zw = u_xlat1.zw;
    vs_TEXCOORD7.xyz = u_xlat2.xyz;
    vs_TEXCOORD8 = in_COLOR0.x;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
in highp  vec2 vs_TEXCOORD0;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
vec2 u_xlat14;
float u_xlat15;
mediump float u_xlat16_24;
vec2 u_xlat26;
ivec2 u_xlati26;
bvec2 u_xlatb26;
vec2 u_xlat30;
float u_xlat33;
mediump float u_xlat16_34;
float u_xlat36;
bool u_xlatb36;
float u_xlat37;
float u_xlat38;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat0.xyz = vec3(u_xlat33) * u_xlat0.xyz;
    u_xlat33 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat3.xyz = vec3(u_xlat33) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat33) + _WorldSpaceLightPos0.xyz;
    u_xlat33 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat4.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat33 = clamp(u_xlat33, 0.0, 1.0);
    u_xlat33 = log2(u_xlat33);
    u_xlat33 = u_xlat33 * 10.0;
    u_xlat33 = exp2(u_xlat33);
    u_xlat33 = u_xlat33 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat36 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat36 * u_xlat36;
    u_xlat36 = u_xlat36 * u_xlat4.x;
    u_xlat36 = u_xlat36 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_34 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_34 = min(u_xlat16_34, 1.0);
        u_xlat16_34 = (-u_xlat16_34) + 1.0;
        u_xlat16_24 = sqrt(u_xlat16_34);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat15 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat15;
        u_xlat15 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat37 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat5.xyz = vec3(u_xlat37) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat30.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat30.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat30.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat37 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat38 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat37 = max(u_xlat37, u_xlat38);
        u_xlat37 = max(u_xlat37, 9.99999996e-13);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat37) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_24) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat15) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat15 = u_xlat15 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat15) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat15 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat5.xy = vec2(u_xlat15) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat15) + u_xlat3.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = vec3(u_xlat15) * u_xlat6.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat38 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat38 = inversesqrt(u_xlat38);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat38) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat14.x = log2(u_xlat15);
        u_xlat14.xy = u_xlat14.xx * vec2(260.0, 40.0);
        u_xlat14.xy = exp2(u_xlat14.xy);
        u_xlat14.xy = u_xlat14.xy * vec2(0.899999976, 0.0900000036);
        u_xlat14.x = u_xlat14.y + u_xlat14.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat14.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat14.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat14.x = max(u_xlat14.x, 0.0299999993);
        u_xlat14.x = min(u_xlat14.x, 0.800000012);
        u_xlat3.x = u_xlat14.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = _LightColor0.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_10.xyz;
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat36 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat36);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb36 = _Fade<0.999000013;
    if(u_xlatb36){
        u_xlat26.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat26.xyxx, (-u_xlat26.xyxx)).xy;
        u_xlat26.xy = fract(u_xlat26.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat26;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat26.x : (-u_xlat26.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat26.y : (-u_xlat26.y);
            u_xlat26 = hlslcc_movcTemp;
        }
        u_xlat26.xy = u_xlat26.xy * vec2(4.0, 4.0);
        u_xlati26.xy = ivec2(u_xlat26.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati26.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati26.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati26.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = (-u_xlat36) * 0.0625 + _Fade;
        u_xlatb36 = u_xlat36<0.0;
        if(u_xlatb36){discard;}
    }
    u_xlatb36 = 1.0<_RetroColorLevels;
    if(u_xlatb36){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb26.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb26.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb26.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = u_xlat36 * 0.0625 + -0.5;
        u_xlat36 = u_xlat36 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat36);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "STEREO_MULTIVIEW_ON" }
"// 11730 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "LIGHTPROBE_SH" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
mediump vec4 u_xlat16_2;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
float u_xlat5;
float u_xlat15;
bool u_xlatb15;
float u_xlat16;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat5 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat5;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyw = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat0.xyw;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat15 = max(abs(u_xlat1.z), 0.25);
    u_xlat15 = u_xlat15 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat15);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat15) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb15 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb15)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD6.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat0 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat0;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat16 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat16 = inversesqrt(u_xlat16);
    u_xlat1.xyz = vec3(u_xlat16) * u_xlat1.xyz;
    u_xlat2.x = dot(u_xlat1.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
    u_xlat2.xyz = u_xlat2.xxx * _LightColor0.xyz;
    vs_TEXCOORD1.xyz = u_xlat2.xyz;
    u_xlat16_3.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_3.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_3.x);
    u_xlat16_2 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_2);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_2);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_2);
    u_xlat16_3.xyz = unity_SHC.xyz * u_xlat16_3.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_4.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_4.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_4.z = dot(unity_SHAb, u_xlat1);
    vs_TEXCOORD7.xyz = u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat16_3.xyz + u_xlat16_4.xyz;
    u_xlat0.y = u_xlat0.y * _ProjectionParams.x;
    u_xlat1.xzw = u_xlat0.xwy * vec3(0.5, 0.5, 0.5);
    vs_TEXCOORD3.zw = u_xlat0.zw;
    vs_TEXCOORD3.xy = u_xlat1.zz + u_xlat1.xw;
    vs_TEXCOORD8 = in_COLOR0.x;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
in highp  vec2 vs_TEXCOORD0;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
vec2 u_xlat14;
float u_xlat15;
mediump float u_xlat16_24;
vec2 u_xlat26;
ivec2 u_xlati26;
bvec2 u_xlatb26;
vec2 u_xlat30;
float u_xlat33;
mediump float u_xlat16_34;
float u_xlat36;
bool u_xlatb36;
float u_xlat37;
float u_xlat38;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat0.xyz = vec3(u_xlat33) * u_xlat0.xyz;
    u_xlat33 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat3.xyz = vec3(u_xlat33) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat33) + _WorldSpaceLightPos0.xyz;
    u_xlat33 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat4.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat33 = clamp(u_xlat33, 0.0, 1.0);
    u_xlat33 = log2(u_xlat33);
    u_xlat33 = u_xlat33 * 10.0;
    u_xlat33 = exp2(u_xlat33);
    u_xlat33 = u_xlat33 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat36 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat36 * u_xlat36;
    u_xlat36 = u_xlat36 * u_xlat4.x;
    u_xlat36 = u_xlat36 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_34 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_34 = min(u_xlat16_34, 1.0);
        u_xlat16_34 = (-u_xlat16_34) + 1.0;
        u_xlat16_24 = sqrt(u_xlat16_34);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat15 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat15;
        u_xlat15 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat37 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat5.xyz = vec3(u_xlat37) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat30.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat30.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat30.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat37 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat38 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat37 = max(u_xlat37, u_xlat38);
        u_xlat37 = max(u_xlat37, 9.99999996e-13);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat37) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_24) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat15) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat15 = u_xlat15 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat15) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat15 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat5.xy = vec2(u_xlat15) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat15) + u_xlat3.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = vec3(u_xlat15) * u_xlat6.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat38 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat38 = inversesqrt(u_xlat38);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat38) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat14.x = log2(u_xlat15);
        u_xlat14.xy = u_xlat14.xx * vec2(260.0, 40.0);
        u_xlat14.xy = exp2(u_xlat14.xy);
        u_xlat14.xy = u_xlat14.xy * vec2(0.899999976, 0.0900000036);
        u_xlat14.x = u_xlat14.y + u_xlat14.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat14.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat14.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat14.x = max(u_xlat14.x, 0.0299999993);
        u_xlat14.x = min(u_xlat14.x, 0.800000012);
        u_xlat3.x = u_xlat14.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = _LightColor0.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_10.xyz;
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat36 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat36);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb36 = _Fade<0.999000013;
    if(u_xlatb36){
        u_xlat26.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat26.xyxx, (-u_xlat26.xyxx)).xy;
        u_xlat26.xy = fract(u_xlat26.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat26;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat26.x : (-u_xlat26.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat26.y : (-u_xlat26.y);
            u_xlat26 = hlslcc_movcTemp;
        }
        u_xlat26.xy = u_xlat26.xy * vec2(4.0, 4.0);
        u_xlati26.xy = ivec2(u_xlat26.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati26.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati26.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati26.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = (-u_xlat36) * 0.0625 + _Fade;
        u_xlatb36 = u_xlat36<0.0;
        if(u_xlatb36){discard;}
    }
    u_xlatb36 = 1.0<_RetroColorLevels;
    if(u_xlatb36){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb26.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb26.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb26.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = u_xlat36 * 0.0625 + -0.5;
        u_xlat36 = u_xlat36 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat36);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "LIGHTPROBE_SH" }
"// 11399 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec3 u_xlat16_3;
mediump vec4 u_xlat16_4;
mediump vec3 u_xlat16_5;
vec4 u_xlat6;
float u_xlat7;
float u_xlat21;
int u_xlati21;
uint u_xlatu21;
bool u_xlatb21;
float u_xlat22;
mediump float u_xlat16_24;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat7 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat7;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyw = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat0.xyw;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    if(u_xlatb21){
        u_xlati21 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati21 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati21].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati21 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati21 + 3)].xyz;
        u_xlat22 = max(abs(u_xlat1.z), 0.25);
        u_xlat22 = u_xlat22 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat22);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat22) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati21 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati21].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati21 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati21 + 3)].xyz;
    }
    u_xlati21 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati21 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati21] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati21 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati21 + 3)];
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat21 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat21 = inversesqrt(u_xlat21);
    u_xlat2.xyz = vec3(u_xlat21) * u_xlat2.xyz;
    u_xlatu21 = gl_ViewID_OVR;
    vs_TEXCOORD6.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu21)].xyz;
    u_xlat0.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.xyz = u_xlat0.xxx * _LightColor0.xyz;
    u_xlat2.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat2);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat2);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat2);
    u_xlat16_4 = u_xlat2.yzzx * u_xlat2.xyzz;
    u_xlat16_5.x = dot(unity_SHBr, u_xlat16_4);
    u_xlat16_5.y = dot(unity_SHBg, u_xlat16_4);
    u_xlat16_5.z = dot(unity_SHBb, u_xlat16_4);
    u_xlat16_24 = u_xlat2.y * u_xlat2.y;
    u_xlat16_24 = u_xlat2.x * u_xlat2.x + (-u_xlat16_24);
    u_xlat16_4.xyz = unity_SHC.xyz * vec3(u_xlat16_24) + u_xlat16_5.xyz;
    vs_TEXCOORD2.xyz = u_xlat16_3.xyz + u_xlat16_4.xyz;
    u_xlat6.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat21 = u_xlat1.y * _ProjectionParams.x;
    u_xlat6.w = u_xlat21 * 0.5;
    vs_TEXCOORD3.xy = u_xlat6.zz + u_xlat6.xw;
    gl_Position = u_xlat1;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    vs_TEXCOORD3.zw = u_xlat1.zw;
    vs_TEXCOORD7.xyz = u_xlat2.xyz;
    vs_TEXCOORD8 = in_COLOR0.x;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
in highp  vec2 vs_TEXCOORD0;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
vec2 u_xlat14;
float u_xlat15;
mediump float u_xlat16_24;
vec2 u_xlat26;
ivec2 u_xlati26;
bvec2 u_xlatb26;
vec2 u_xlat30;
float u_xlat33;
mediump float u_xlat16_34;
float u_xlat36;
bool u_xlatb36;
float u_xlat37;
float u_xlat38;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat0.xyz = vec3(u_xlat33) * u_xlat0.xyz;
    u_xlat33 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat3.xyz = vec3(u_xlat33) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat33) + _WorldSpaceLightPos0.xyz;
    u_xlat33 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat4.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat33 = clamp(u_xlat33, 0.0, 1.0);
    u_xlat33 = log2(u_xlat33);
    u_xlat33 = u_xlat33 * 10.0;
    u_xlat33 = exp2(u_xlat33);
    u_xlat33 = u_xlat33 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat36 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat36 * u_xlat36;
    u_xlat36 = u_xlat36 * u_xlat4.x;
    u_xlat36 = u_xlat36 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_34 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_34 = min(u_xlat16_34, 1.0);
        u_xlat16_34 = (-u_xlat16_34) + 1.0;
        u_xlat16_24 = sqrt(u_xlat16_34);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat15 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat15;
        u_xlat15 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat37 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat5.xyz = vec3(u_xlat37) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat30.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat30.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat30.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat37 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat38 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat37 = max(u_xlat37, u_xlat38);
        u_xlat37 = max(u_xlat37, 9.99999996e-13);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat37) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_24) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat15) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat15 = u_xlat15 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat15) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat15 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat5.xy = vec2(u_xlat15) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat15) + u_xlat3.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = vec3(u_xlat15) * u_xlat6.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat38 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat38 = inversesqrt(u_xlat38);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat38) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat14.x = log2(u_xlat15);
        u_xlat14.xy = u_xlat14.xx * vec2(260.0, 40.0);
        u_xlat14.xy = exp2(u_xlat14.xy);
        u_xlat14.xy = u_xlat14.xy * vec2(0.899999976, 0.0900000036);
        u_xlat14.x = u_xlat14.y + u_xlat14.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat14.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat14.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat14.x = max(u_xlat14.x, 0.0299999993);
        u_xlat14.x = min(u_xlat14.x, 0.800000012);
        u_xlat3.x = u_xlat14.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = _LightColor0.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_10.xyz;
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat36 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat36);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb36 = _Fade<0.999000013;
    if(u_xlatb36){
        u_xlat26.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat26.xyxx, (-u_xlat26.xyxx)).xy;
        u_xlat26.xy = fract(u_xlat26.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat26;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat26.x : (-u_xlat26.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat26.y : (-u_xlat26.y);
            u_xlat26 = hlslcc_movcTemp;
        }
        u_xlat26.xy = u_xlat26.xy * vec2(4.0, 4.0);
        u_xlati26.xy = ivec2(u_xlat26.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati26.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati26.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati26.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = (-u_xlat36) * 0.0625 + _Fade;
        u_xlatb36 = u_xlat36<0.0;
        if(u_xlatb36){discard;}
    }
    u_xlatb36 = 1.0<_RetroColorLevels;
    if(u_xlatb36){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb26.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb26.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb26.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = u_xlat36 * 0.0625 + -0.5;
        u_xlat36 = u_xlat36 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat36);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" }
"// 11730 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
vec3 u_xlat3;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
float u_xlat6;
float u_xlat18;
bool u_xlatb18;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat6 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat6;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat1.zzz + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat18 = max(abs(u_xlat2.z), 0.25);
    u_xlat18 = u_xlat18 * _RetroSnap;
    u_xlat2.xy = u_xlat2.xy / vec2(u_xlat18);
    u_xlat2.xy = roundEven(u_xlat2.xy);
    u_xlat2.xy = vec2(u_xlat18) * u_xlat2.xy;
    u_xlat3.xyz = u_xlat2.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat2.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat2.xxx + u_xlat3.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat2.zzz + u_xlat2.xyw;
    u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb18 = 0.0<_RetroSnap;
    u_xlat1.xyz = (bool(u_xlatb18)) ? u_xlat2.xyz : u_xlat1.xyz;
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat2;
    vs_TEXCOORD6.xyz = (-u_xlat1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat1 = u_xlat2 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat2.xyz = vec3(u_xlat18) * u_xlat2.xyz;
    u_xlat18 = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat18 = clamp(u_xlat18, 0.0, 1.0);
    u_xlat3.xyz = vec3(u_xlat18) * _LightColor0.xyz;
    vs_TEXCOORD1.xyz = u_xlat3.xyz;
    u_xlat16_4.x = u_xlat2.y * u_xlat2.y;
    u_xlat16_4.x = u_xlat2.x * u_xlat2.x + (-u_xlat16_4.x);
    u_xlat16_3 = u_xlat2.yzzx * u_xlat2.xyzz;
    u_xlat16_5.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_5.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_5.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_4.xyz = unity_SHC.xyz * u_xlat16_4.xxx + u_xlat16_5.xyz;
    u_xlat2.w = 1.0;
    u_xlat16_5.x = dot(unity_SHAr, u_xlat2);
    u_xlat16_5.y = dot(unity_SHAg, u_xlat2);
    u_xlat16_5.z = dot(unity_SHAb, u_xlat2);
    vs_TEXCOORD7.xyz = u_xlat2.xyz;
    vs_TEXCOORD2.xyz = u_xlat16_4.xyz + u_xlat16_5.xyz;
    u_xlat18 = u_xlat1.y * _ProjectionParams.x;
    u_xlat2.w = u_xlat18 * 0.5;
    u_xlat2.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD3.zw = u_xlat1.zw;
    vs_TEXCOORD3.xy = u_xlat2.zz + u_xlat2.xw;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD8 = in_COLOR0.x;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
UNITY_LOCATION(3) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(4) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
mediump vec3 u_xlat16_11;
vec2 u_xlat15;
float u_xlat16;
mediump float u_xlat16_26;
vec2 u_xlat28;
ivec2 u_xlati28;
bvec2 u_xlatb28;
vec2 u_xlat32;
float u_xlat36;
mediump float u_xlat16_37;
float u_xlat39;
bool u_xlatb39;
float u_xlat40;
float u_xlat41;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat0.xyz = vec3(u_xlat36) * u_xlat0.xyz;
    u_xlat36 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat3.xyz = vec3(u_xlat36) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat36) + _WorldSpaceLightPos0.xyz;
    u_xlat36 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat4.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat36 = log2(u_xlat36);
    u_xlat36 = u_xlat36 * 10.0;
    u_xlat36 = exp2(u_xlat36);
    u_xlat36 = u_xlat36 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat39 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat39 * u_xlat39;
    u_xlat39 = u_xlat39 * u_xlat4.x;
    u_xlat39 = u_xlat39 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_37 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_37 = min(u_xlat16_37, 1.0);
        u_xlat16_37 = (-u_xlat16_37) + 1.0;
        u_xlat16_26 = sqrt(u_xlat16_37);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat16 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat16;
        u_xlat16 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat40 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat5.xyz = vec3(u_xlat40) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat32.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat32.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat32.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat40 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat41 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat40 = max(u_xlat40, u_xlat41);
        u_xlat40 = max(u_xlat40, 9.99999996e-13);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat40) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_26) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat16) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat16 = u_xlat16 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat16) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat16 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat5.xy = vec2(u_xlat16) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat16) + u_xlat3.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = vec3(u_xlat16) * u_xlat6.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat41 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat41 = inversesqrt(u_xlat41);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat41) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat15.x = log2(u_xlat16);
        u_xlat15.xy = u_xlat15.xx * vec2(260.0, 40.0);
        u_xlat15.xy = exp2(u_xlat15.xy);
        u_xlat15.xy = u_xlat15.xy * vec2(0.899999976, 0.0900000036);
        u_xlat15.x = u_xlat15.y + u_xlat15.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat15.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat15.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat15.x = max(u_xlat15.x, 0.0299999993);
        u_xlat15.x = min(u_xlat15.x, 0.800000012);
        u_xlat3.x = u_xlat15.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat4.x = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat4.x = u_xlat4.x * u_xlat16 + _LightShadowData.x;
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz * u_xlat4.xxx + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = u_xlat4.xxx * _LightColor0.xyz;
    u_xlat16_11.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = u_xlat16_10.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_11.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat39) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat39 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat39);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb39 = _Fade<0.999000013;
    if(u_xlatb39){
        u_xlat28.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat28.xyxx, (-u_xlat28.xyxx)).xy;
        u_xlat28.xy = fract(u_xlat28.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat28;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat28.x : (-u_xlat28.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat28.y : (-u_xlat28.y);
            u_xlat28 = hlslcc_movcTemp;
        }
        u_xlat28.xy = u_xlat28.xy * vec2(4.0, 4.0);
        u_xlati28.xy = ivec2(u_xlat28.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati28.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati28.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati28.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = (-u_xlat39) * 0.0625 + _Fade;
        u_xlatb39 = u_xlat39<0.0;
        if(u_xlatb39){discard;}
    }
    u_xlatb39 = 1.0<_RetroColorLevels;
    if(u_xlatb39){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb28.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb28.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb28.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = u_xlat39 * 0.0625 + -0.5;
        u_xlat39 = u_xlat39 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat39);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" }
"// 11887 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec3 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
vec4 u_xlat4;
mediump vec3 u_xlat16_4;
mediump vec4 u_xlat16_5;
mediump vec3 u_xlat16_6;
vec4 u_xlat7;
float u_xlat8;
float u_xlat24;
int u_xlati24;
uint u_xlatu24;
bool u_xlatb24;
float u_xlat25;
mediump float u_xlat16_28;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat8 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat8;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlatb24 = 0.0<_RetroSnap;
    if(u_xlatb24){
        u_xlati24 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 1)].xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati24].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 2)].xyz * u_xlat1.zzz + u_xlat2.xyz;
        u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 3)].xyz;
        u_xlat25 = max(abs(u_xlat2.z), 0.25);
        u_xlat25 = u_xlat25 * _RetroSnap;
        u_xlat2.xy = u_xlat2.xy / vec2(u_xlat25);
        u_xlat2.xy = roundEven(u_xlat2.xy);
        u_xlat2.xy = vec2(u_xlat25) * u_xlat2.xy;
        u_xlat3.xyz = u_xlat2.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 1)].xyz;
        u_xlat2.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati24].xyz * u_xlat2.xxx + u_xlat3.xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 2)].xyz * u_xlat2.zzz + u_xlat2.xyw;
        u_xlat1.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 3)].xyz;
    }
    u_xlati24 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati24] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 2)] * u_xlat1.zzzz + u_xlat2;
    u_xlat2 = u_xlat2 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 3)];
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat24 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat3.xyz = vec3(u_xlat24) * u_xlat3.xyz;
    u_xlatu24 = gl_ViewID_OVR;
    vs_TEXCOORD6.xyz = (-u_xlat1.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu24)].xyz;
    u_xlat24 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat1.xyz = vec3(u_xlat24) * _LightColor0.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_4.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_4.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_4.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_5 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_5);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_5);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_5);
    u_xlat16_28 = u_xlat3.y * u_xlat3.y;
    u_xlat16_28 = u_xlat3.x * u_xlat3.x + (-u_xlat16_28);
    u_xlat16_5.xyz = unity_SHC.xyz * vec3(u_xlat16_28) + u_xlat16_6.xyz;
    vs_TEXCOORD2.xyz = u_xlat16_4.xyz + u_xlat16_5.xyz;
    u_xlat7.xz = u_xlat2.xw * vec2(0.5, 0.5);
    u_xlat24 = u_xlat2.y * _ProjectionParams.x;
    u_xlat7.w = u_xlat24 * 0.5;
    vs_TEXCOORD3.xy = u_xlat7.zz + u_xlat7.xw;
    u_xlat4 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat4 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat4;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat4;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat4 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat4;
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat4;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat4;
    gl_Position = u_xlat2;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat1.xyz;
    vs_TEXCOORD3.zw = u_xlat2.zw;
    vs_TEXCOORD7.xyz = u_xlat3.xyz;
    vs_TEXCOORD8 = in_COLOR0.x;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
UNITY_LOCATION(3) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(4) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
mediump vec3 u_xlat16_11;
vec2 u_xlat15;
float u_xlat16;
mediump float u_xlat16_26;
vec2 u_xlat28;
ivec2 u_xlati28;
bvec2 u_xlatb28;
vec2 u_xlat32;
float u_xlat36;
mediump float u_xlat16_37;
float u_xlat39;
bool u_xlatb39;
float u_xlat40;
float u_xlat41;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat0.xyz = vec3(u_xlat36) * u_xlat0.xyz;
    u_xlat36 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat3.xyz = vec3(u_xlat36) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat36) + _WorldSpaceLightPos0.xyz;
    u_xlat36 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat4.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat36 = log2(u_xlat36);
    u_xlat36 = u_xlat36 * 10.0;
    u_xlat36 = exp2(u_xlat36);
    u_xlat36 = u_xlat36 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat39 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat39 * u_xlat39;
    u_xlat39 = u_xlat39 * u_xlat4.x;
    u_xlat39 = u_xlat39 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_37 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_37 = min(u_xlat16_37, 1.0);
        u_xlat16_37 = (-u_xlat16_37) + 1.0;
        u_xlat16_26 = sqrt(u_xlat16_37);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat16 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat16;
        u_xlat16 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat40 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat5.xyz = vec3(u_xlat40) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat32.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat32.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat32.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat40 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat41 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat40 = max(u_xlat40, u_xlat41);
        u_xlat40 = max(u_xlat40, 9.99999996e-13);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat40) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_26) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat16) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat16 = u_xlat16 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat16) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat16 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat5.xy = vec2(u_xlat16) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat16) + u_xlat3.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = vec3(u_xlat16) * u_xlat6.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat41 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat41 = inversesqrt(u_xlat41);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat41) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat15.x = log2(u_xlat16);
        u_xlat15.xy = u_xlat15.xx * vec2(260.0, 40.0);
        u_xlat15.xy = exp2(u_xlat15.xy);
        u_xlat15.xy = u_xlat15.xy * vec2(0.899999976, 0.0900000036);
        u_xlat15.x = u_xlat15.y + u_xlat15.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat15.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat15.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat15.x = max(u_xlat15.x, 0.0299999993);
        u_xlat15.x = min(u_xlat15.x, 0.800000012);
        u_xlat3.x = u_xlat15.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat4.x = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat4.x = u_xlat4.x * u_xlat16 + _LightShadowData.x;
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz * u_xlat4.xxx + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = u_xlat4.xxx * _LightColor0.xyz;
    u_xlat16_11.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = u_xlat16_10.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_11.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat39) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat39 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat39);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb39 = _Fade<0.999000013;
    if(u_xlatb39){
        u_xlat28.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat28.xyxx, (-u_xlat28.xyxx)).xy;
        u_xlat28.xy = fract(u_xlat28.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat28;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat28.x : (-u_xlat28.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat28.y : (-u_xlat28.y);
            u_xlat28 = hlslcc_movcTemp;
        }
        u_xlat28.xy = u_xlat28.xy * vec2(4.0, 4.0);
        u_xlati28.xy = ivec2(u_xlat28.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati28.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati28.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati28.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = (-u_xlat39) * 0.0625 + _Fade;
        u_xlatb39 = u_xlat39<0.0;
        if(u_xlatb39){discard;}
    }
    u_xlatb39 = 1.0<_RetroColorLevels;
    if(u_xlatb39){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb28.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb28.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb28.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = u_xlat39 * 0.0625 + -0.5;
        u_xlat39 = u_xlat39 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat39);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
"// 12234 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "SHADOWS_SCREEN" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
vec3 u_xlat3;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
float u_xlat6;
float u_xlat18;
bool u_xlatb18;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat6 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat6;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat1.zzz + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat18 = max(abs(u_xlat2.z), 0.25);
    u_xlat18 = u_xlat18 * _RetroSnap;
    u_xlat2.xy = u_xlat2.xy / vec2(u_xlat18);
    u_xlat2.xy = roundEven(u_xlat2.xy);
    u_xlat2.xy = vec2(u_xlat18) * u_xlat2.xy;
    u_xlat3.xyz = u_xlat2.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat2.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat2.xxx + u_xlat3.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat2.zzz + u_xlat2.xyw;
    u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb18 = 0.0<_RetroSnap;
    u_xlat1.xyz = (bool(u_xlatb18)) ? u_xlat2.xyz : u_xlat1.xyz;
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat2;
    vs_TEXCOORD6.xyz = (-u_xlat1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat1 = u_xlat2 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat2.xyz = vec3(u_xlat18) * u_xlat2.xyz;
    u_xlat18 = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat18 = clamp(u_xlat18, 0.0, 1.0);
    u_xlat3.xyz = vec3(u_xlat18) * _LightColor0.xyz;
    vs_TEXCOORD1.xyz = u_xlat3.xyz;
    u_xlat16_4.x = u_xlat2.y * u_xlat2.y;
    u_xlat16_4.x = u_xlat2.x * u_xlat2.x + (-u_xlat16_4.x);
    u_xlat16_3 = u_xlat2.yzzx * u_xlat2.xyzz;
    u_xlat16_5.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_5.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_5.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_4.xyz = unity_SHC.xyz * u_xlat16_4.xxx + u_xlat16_5.xyz;
    u_xlat2.w = 1.0;
    u_xlat16_5.x = dot(unity_SHAr, u_xlat2);
    u_xlat16_5.y = dot(unity_SHAg, u_xlat2);
    u_xlat16_5.z = dot(unity_SHAb, u_xlat2);
    vs_TEXCOORD7.xyz = u_xlat2.xyz;
    vs_TEXCOORD2.xyz = u_xlat16_4.xyz + u_xlat16_5.xyz;
    u_xlat18 = u_xlat1.y * _ProjectionParams.x;
    u_xlat2.w = u_xlat18 * 0.5;
    u_xlat2.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD3.zw = u_xlat1.zw;
    vs_TEXCOORD3.xy = u_xlat2.zz + u_xlat2.xw;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD8 = in_COLOR0.x;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
UNITY_LOCATION(3) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(4) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
mediump vec3 u_xlat16_11;
vec2 u_xlat15;
float u_xlat16;
mediump float u_xlat16_26;
vec2 u_xlat28;
ivec2 u_xlati28;
bvec2 u_xlatb28;
vec2 u_xlat32;
float u_xlat36;
mediump float u_xlat16_37;
float u_xlat39;
bool u_xlatb39;
float u_xlat40;
float u_xlat41;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat0.xyz = vec3(u_xlat36) * u_xlat0.xyz;
    u_xlat36 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat3.xyz = vec3(u_xlat36) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat36) + _WorldSpaceLightPos0.xyz;
    u_xlat36 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat4.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat36 = log2(u_xlat36);
    u_xlat36 = u_xlat36 * 10.0;
    u_xlat36 = exp2(u_xlat36);
    u_xlat36 = u_xlat36 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat39 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat39 * u_xlat39;
    u_xlat39 = u_xlat39 * u_xlat4.x;
    u_xlat39 = u_xlat39 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_37 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_37 = min(u_xlat16_37, 1.0);
        u_xlat16_37 = (-u_xlat16_37) + 1.0;
        u_xlat16_26 = sqrt(u_xlat16_37);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat16 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat16;
        u_xlat16 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat40 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat5.xyz = vec3(u_xlat40) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat32.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat32.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat32.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat40 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat41 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat40 = max(u_xlat40, u_xlat41);
        u_xlat40 = max(u_xlat40, 9.99999996e-13);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat40) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_26) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat16) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat16 = u_xlat16 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat16) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat16 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat5.xy = vec2(u_xlat16) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat16) + u_xlat3.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = vec3(u_xlat16) * u_xlat6.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat41 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat41 = inversesqrt(u_xlat41);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat41) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat15.x = log2(u_xlat16);
        u_xlat15.xy = u_xlat15.xx * vec2(260.0, 40.0);
        u_xlat15.xy = exp2(u_xlat15.xy);
        u_xlat15.xy = u_xlat15.xy * vec2(0.899999976, 0.0900000036);
        u_xlat15.x = u_xlat15.y + u_xlat15.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat15.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat15.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat15.x = max(u_xlat15.x, 0.0299999993);
        u_xlat15.x = min(u_xlat15.x, 0.800000012);
        u_xlat3.x = u_xlat15.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat4.x = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat4.x = u_xlat4.x * u_xlat16 + _LightShadowData.x;
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz * u_xlat4.xxx + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = u_xlat4.xxx * _LightColor0.xyz;
    u_xlat16_11.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = u_xlat16_10.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_11.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat39) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat39 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat39);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb39 = _Fade<0.999000013;
    if(u_xlatb39){
        u_xlat28.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat28.xyxx, (-u_xlat28.xyxx)).xy;
        u_xlat28.xy = fract(u_xlat28.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat28;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat28.x : (-u_xlat28.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat28.y : (-u_xlat28.y);
            u_xlat28 = hlslcc_movcTemp;
        }
        u_xlat28.xy = u_xlat28.xy * vec2(4.0, 4.0);
        u_xlati28.xy = ivec2(u_xlat28.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati28.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati28.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati28.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = (-u_xlat39) * 0.0625 + _Fade;
        u_xlatb39 = u_xlat39<0.0;
        if(u_xlatb39){discard;}
    }
    u_xlatb39 = 1.0<_RetroColorLevels;
    if(u_xlatb39){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb28.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb28.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb28.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = u_xlat39 * 0.0625 + -0.5;
        u_xlat39 = u_xlat39 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat39);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "SHADOWS_SCREEN" }
"// 11887 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec3 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
vec4 u_xlat4;
mediump vec3 u_xlat16_4;
mediump vec4 u_xlat16_5;
mediump vec3 u_xlat16_6;
vec4 u_xlat7;
float u_xlat8;
float u_xlat24;
int u_xlati24;
uint u_xlatu24;
bool u_xlatb24;
float u_xlat25;
mediump float u_xlat16_28;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat8 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat8;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlatb24 = 0.0<_RetroSnap;
    if(u_xlatb24){
        u_xlati24 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 1)].xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati24].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 2)].xyz * u_xlat1.zzz + u_xlat2.xyz;
        u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 3)].xyz;
        u_xlat25 = max(abs(u_xlat2.z), 0.25);
        u_xlat25 = u_xlat25 * _RetroSnap;
        u_xlat2.xy = u_xlat2.xy / vec2(u_xlat25);
        u_xlat2.xy = roundEven(u_xlat2.xy);
        u_xlat2.xy = vec2(u_xlat25) * u_xlat2.xy;
        u_xlat3.xyz = u_xlat2.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 1)].xyz;
        u_xlat2.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati24].xyz * u_xlat2.xxx + u_xlat3.xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 2)].xyz * u_xlat2.zzz + u_xlat2.xyw;
        u_xlat1.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 3)].xyz;
    }
    u_xlati24 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati24] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 2)] * u_xlat1.zzzz + u_xlat2;
    u_xlat2 = u_xlat2 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 3)];
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat24 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat3.xyz = vec3(u_xlat24) * u_xlat3.xyz;
    u_xlatu24 = gl_ViewID_OVR;
    vs_TEXCOORD6.xyz = (-u_xlat1.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu24)].xyz;
    u_xlat24 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat1.xyz = vec3(u_xlat24) * _LightColor0.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_4.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_4.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_4.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_5 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_5);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_5);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_5);
    u_xlat16_28 = u_xlat3.y * u_xlat3.y;
    u_xlat16_28 = u_xlat3.x * u_xlat3.x + (-u_xlat16_28);
    u_xlat16_5.xyz = unity_SHC.xyz * vec3(u_xlat16_28) + u_xlat16_6.xyz;
    vs_TEXCOORD2.xyz = u_xlat16_4.xyz + u_xlat16_5.xyz;
    u_xlat7.xz = u_xlat2.xw * vec2(0.5, 0.5);
    u_xlat24 = u_xlat2.y * _ProjectionParams.x;
    u_xlat7.w = u_xlat24 * 0.5;
    vs_TEXCOORD3.xy = u_xlat7.zz + u_xlat7.xw;
    u_xlat4 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat4 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat4;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat4;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat4 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat4;
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat4;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat4;
    gl_Position = u_xlat2;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat1.xyz;
    vs_TEXCOORD3.zw = u_xlat2.zw;
    vs_TEXCOORD7.xyz = u_xlat3.xyz;
    vs_TEXCOORD8 = in_COLOR0.x;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
UNITY_LOCATION(3) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(4) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
mediump vec3 u_xlat16_11;
vec2 u_xlat15;
float u_xlat16;
mediump float u_xlat16_26;
vec2 u_xlat28;
ivec2 u_xlati28;
bvec2 u_xlatb28;
vec2 u_xlat32;
float u_xlat36;
mediump float u_xlat16_37;
float u_xlat39;
bool u_xlatb39;
float u_xlat40;
float u_xlat41;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat0.xyz = vec3(u_xlat36) * u_xlat0.xyz;
    u_xlat36 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat3.xyz = vec3(u_xlat36) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat36) + _WorldSpaceLightPos0.xyz;
    u_xlat36 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat4.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat36 = log2(u_xlat36);
    u_xlat36 = u_xlat36 * 10.0;
    u_xlat36 = exp2(u_xlat36);
    u_xlat36 = u_xlat36 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat39 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat39 * u_xlat39;
    u_xlat39 = u_xlat39 * u_xlat4.x;
    u_xlat39 = u_xlat39 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_37 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_37 = min(u_xlat16_37, 1.0);
        u_xlat16_37 = (-u_xlat16_37) + 1.0;
        u_xlat16_26 = sqrt(u_xlat16_37);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat16 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat16;
        u_xlat16 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat40 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat5.xyz = vec3(u_xlat40) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat32.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat32.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat32.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat40 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat41 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat40 = max(u_xlat40, u_xlat41);
        u_xlat40 = max(u_xlat40, 9.99999996e-13);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat40) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_26) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat16) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat16 = u_xlat16 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat16) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat16 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat5.xy = vec2(u_xlat16) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat16) + u_xlat3.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = vec3(u_xlat16) * u_xlat6.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat41 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat41 = inversesqrt(u_xlat41);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat41) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat15.x = log2(u_xlat16);
        u_xlat15.xy = u_xlat15.xx * vec2(260.0, 40.0);
        u_xlat15.xy = exp2(u_xlat15.xy);
        u_xlat15.xy = u_xlat15.xy * vec2(0.899999976, 0.0900000036);
        u_xlat15.x = u_xlat15.y + u_xlat15.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat15.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat15.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat15.x = max(u_xlat15.x, 0.0299999993);
        u_xlat15.x = min(u_xlat15.x, 0.800000012);
        u_xlat3.x = u_xlat15.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat4.x = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat4.x = u_xlat4.x * u_xlat16 + _LightShadowData.x;
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz * u_xlat4.xxx + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = u_xlat4.xxx * _LightColor0.xyz;
    u_xlat16_11.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = u_xlat16_10.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_11.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat39) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat39 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat39);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb39 = _Fade<0.999000013;
    if(u_xlatb39){
        u_xlat28.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat28.xyxx, (-u_xlat28.xyxx)).xy;
        u_xlat28.xy = fract(u_xlat28.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat28;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat28.x : (-u_xlat28.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat28.y : (-u_xlat28.y);
            u_xlat28 = hlslcc_movcTemp;
        }
        u_xlat28.xy = u_xlat28.xy * vec2(4.0, 4.0);
        u_xlati28.xy = ivec2(u_xlat28.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati28.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati28.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati28.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = (-u_xlat39) * 0.0625 + _Fade;
        u_xlatb39 = u_xlat39<0.0;
        if(u_xlatb39){discard;}
    }
    u_xlatb39 = 1.0<_RetroColorLevels;
    if(u_xlatb39){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb28.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb28.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb28.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = u_xlat39 * 0.0625 + -0.5;
        u_xlat39 = u_xlat39 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat39);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
"// 12234 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "SHADOWS_SCREEN" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
vec3 u_xlat3;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
float u_xlat6;
float u_xlat18;
bool u_xlatb18;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat6 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat6;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat1.zzz + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat18 = max(abs(u_xlat2.z), 0.25);
    u_xlat18 = u_xlat18 * _RetroSnap;
    u_xlat2.xy = u_xlat2.xy / vec2(u_xlat18);
    u_xlat2.xy = roundEven(u_xlat2.xy);
    u_xlat2.xy = vec2(u_xlat18) * u_xlat2.xy;
    u_xlat3.xyz = u_xlat2.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat2.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat2.xxx + u_xlat3.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat2.zzz + u_xlat2.xyw;
    u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb18 = 0.0<_RetroSnap;
    u_xlat1.xyz = (bool(u_xlatb18)) ? u_xlat2.xyz : u_xlat1.xyz;
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat2;
    vs_TEXCOORD6.xyz = (-u_xlat1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat1 = u_xlat2 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat2.xyz = vec3(u_xlat18) * u_xlat2.xyz;
    u_xlat18 = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat18 = clamp(u_xlat18, 0.0, 1.0);
    u_xlat3.xyz = vec3(u_xlat18) * _LightColor0.xyz;
    vs_TEXCOORD1.xyz = u_xlat3.xyz;
    u_xlat16_4.x = u_xlat2.y * u_xlat2.y;
    u_xlat16_4.x = u_xlat2.x * u_xlat2.x + (-u_xlat16_4.x);
    u_xlat16_3 = u_xlat2.yzzx * u_xlat2.xyzz;
    u_xlat16_5.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_5.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_5.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_4.xyz = unity_SHC.xyz * u_xlat16_4.xxx + u_xlat16_5.xyz;
    u_xlat2.w = 1.0;
    u_xlat16_5.x = dot(unity_SHAr, u_xlat2);
    u_xlat16_5.y = dot(unity_SHAg, u_xlat2);
    u_xlat16_5.z = dot(unity_SHAb, u_xlat2);
    vs_TEXCOORD7.xyz = u_xlat2.xyz;
    vs_TEXCOORD2.xyz = u_xlat16_4.xyz + u_xlat16_5.xyz;
    u_xlat18 = u_xlat1.y * _ProjectionParams.x;
    u_xlat2.w = u_xlat18 * 0.5;
    u_xlat2.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD3.zw = u_xlat1.zw;
    vs_TEXCOORD3.xy = u_xlat2.zz + u_xlat2.xw;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD8 = in_COLOR0.x;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
UNITY_LOCATION(3) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(4) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
mediump vec3 u_xlat16_11;
vec2 u_xlat15;
float u_xlat16;
mediump float u_xlat16_26;
vec2 u_xlat28;
ivec2 u_xlati28;
bvec2 u_xlatb28;
vec2 u_xlat32;
float u_xlat36;
mediump float u_xlat16_37;
float u_xlat39;
bool u_xlatb39;
float u_xlat40;
float u_xlat41;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat0.xyz = vec3(u_xlat36) * u_xlat0.xyz;
    u_xlat36 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat3.xyz = vec3(u_xlat36) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat36) + _WorldSpaceLightPos0.xyz;
    u_xlat36 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat4.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat36 = log2(u_xlat36);
    u_xlat36 = u_xlat36 * 10.0;
    u_xlat36 = exp2(u_xlat36);
    u_xlat36 = u_xlat36 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat39 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat39 * u_xlat39;
    u_xlat39 = u_xlat39 * u_xlat4.x;
    u_xlat39 = u_xlat39 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_37 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_37 = min(u_xlat16_37, 1.0);
        u_xlat16_37 = (-u_xlat16_37) + 1.0;
        u_xlat16_26 = sqrt(u_xlat16_37);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat16 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat16;
        u_xlat16 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat40 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat5.xyz = vec3(u_xlat40) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat32.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat32.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat32.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat40 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat41 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat40 = max(u_xlat40, u_xlat41);
        u_xlat40 = max(u_xlat40, 9.99999996e-13);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat40) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_26) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat16) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat16 = u_xlat16 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat16) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat16 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat5.xy = vec2(u_xlat16) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat16) + u_xlat3.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = vec3(u_xlat16) * u_xlat6.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat41 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat41 = inversesqrt(u_xlat41);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat41) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat15.x = log2(u_xlat16);
        u_xlat15.xy = u_xlat15.xx * vec2(260.0, 40.0);
        u_xlat15.xy = exp2(u_xlat15.xy);
        u_xlat15.xy = u_xlat15.xy * vec2(0.899999976, 0.0900000036);
        u_xlat15.x = u_xlat15.y + u_xlat15.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat15.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat15.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat15.x = max(u_xlat15.x, 0.0299999993);
        u_xlat15.x = min(u_xlat15.x, 0.800000012);
        u_xlat3.x = u_xlat15.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat4.x = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat4.x = u_xlat4.x * u_xlat16 + _LightShadowData.x;
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz * u_xlat4.xxx + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = u_xlat4.xxx * _LightColor0.xyz;
    u_xlat16_11.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = u_xlat16_10.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_11.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat39) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat39 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat39);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb39 = _Fade<0.999000013;
    if(u_xlatb39){
        u_xlat28.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat28.xyxx, (-u_xlat28.xyxx)).xy;
        u_xlat28.xy = fract(u_xlat28.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat28;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat28.x : (-u_xlat28.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat28.y : (-u_xlat28.y);
            u_xlat28 = hlslcc_movcTemp;
        }
        u_xlat28.xy = u_xlat28.xy * vec2(4.0, 4.0);
        u_xlati28.xy = ivec2(u_xlat28.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati28.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati28.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati28.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = (-u_xlat39) * 0.0625 + _Fade;
        u_xlatb39 = u_xlat39<0.0;
        if(u_xlatb39){discard;}
    }
    u_xlatb39 = 1.0<_RetroColorLevels;
    if(u_xlatb39){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb28.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb28.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb28.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = u_xlat39 * 0.0625 + -0.5;
        u_xlat39 = u_xlat39 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat39);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "SHADOWS_SCREEN" }
"// 11887 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec3 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
vec4 u_xlat4;
mediump vec3 u_xlat16_4;
mediump vec4 u_xlat16_5;
mediump vec3 u_xlat16_6;
vec4 u_xlat7;
float u_xlat8;
float u_xlat24;
int u_xlati24;
uint u_xlatu24;
bool u_xlatb24;
float u_xlat25;
mediump float u_xlat16_28;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat8 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat8;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlatb24 = 0.0<_RetroSnap;
    if(u_xlatb24){
        u_xlati24 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 1)].xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati24].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 2)].xyz * u_xlat1.zzz + u_xlat2.xyz;
        u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 3)].xyz;
        u_xlat25 = max(abs(u_xlat2.z), 0.25);
        u_xlat25 = u_xlat25 * _RetroSnap;
        u_xlat2.xy = u_xlat2.xy / vec2(u_xlat25);
        u_xlat2.xy = roundEven(u_xlat2.xy);
        u_xlat2.xy = vec2(u_xlat25) * u_xlat2.xy;
        u_xlat3.xyz = u_xlat2.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 1)].xyz;
        u_xlat2.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati24].xyz * u_xlat2.xxx + u_xlat3.xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 2)].xyz * u_xlat2.zzz + u_xlat2.xyw;
        u_xlat1.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 3)].xyz;
    }
    u_xlati24 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati24] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 2)] * u_xlat1.zzzz + u_xlat2;
    u_xlat2 = u_xlat2 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 3)];
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat24 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat3.xyz = vec3(u_xlat24) * u_xlat3.xyz;
    u_xlatu24 = gl_ViewID_OVR;
    vs_TEXCOORD6.xyz = (-u_xlat1.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu24)].xyz;
    u_xlat24 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat1.xyz = vec3(u_xlat24) * _LightColor0.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_4.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_4.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_4.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_5 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_5);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_5);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_5);
    u_xlat16_28 = u_xlat3.y * u_xlat3.y;
    u_xlat16_28 = u_xlat3.x * u_xlat3.x + (-u_xlat16_28);
    u_xlat16_5.xyz = unity_SHC.xyz * vec3(u_xlat16_28) + u_xlat16_6.xyz;
    vs_TEXCOORD2.xyz = u_xlat16_4.xyz + u_xlat16_5.xyz;
    u_xlat7.xz = u_xlat2.xw * vec2(0.5, 0.5);
    u_xlat24 = u_xlat2.y * _ProjectionParams.x;
    u_xlat7.w = u_xlat24 * 0.5;
    vs_TEXCOORD3.xy = u_xlat7.zz + u_xlat7.xw;
    u_xlat4 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat4 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat4;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat4;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat4 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat4;
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat4;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat4;
    gl_Position = u_xlat2;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat1.xyz;
    vs_TEXCOORD3.zw = u_xlat2.zw;
    vs_TEXCOORD7.xyz = u_xlat3.xyz;
    vs_TEXCOORD8 = in_COLOR0.x;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
UNITY_LOCATION(3) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(4) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
mediump vec3 u_xlat16_11;
vec2 u_xlat15;
float u_xlat16;
mediump float u_xlat16_26;
vec2 u_xlat28;
ivec2 u_xlati28;
bvec2 u_xlatb28;
vec2 u_xlat32;
float u_xlat36;
mediump float u_xlat16_37;
float u_xlat39;
bool u_xlatb39;
float u_xlat40;
float u_xlat41;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat0.xyz = vec3(u_xlat36) * u_xlat0.xyz;
    u_xlat36 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat3.xyz = vec3(u_xlat36) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat36) + _WorldSpaceLightPos0.xyz;
    u_xlat36 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat4.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat36 = log2(u_xlat36);
    u_xlat36 = u_xlat36 * 10.0;
    u_xlat36 = exp2(u_xlat36);
    u_xlat36 = u_xlat36 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat39 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat39 * u_xlat39;
    u_xlat39 = u_xlat39 * u_xlat4.x;
    u_xlat39 = u_xlat39 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_37 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_37 = min(u_xlat16_37, 1.0);
        u_xlat16_37 = (-u_xlat16_37) + 1.0;
        u_xlat16_26 = sqrt(u_xlat16_37);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat16 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat16;
        u_xlat16 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat40 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat5.xyz = vec3(u_xlat40) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat32.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat32.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat32.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat40 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat41 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat40 = max(u_xlat40, u_xlat41);
        u_xlat40 = max(u_xlat40, 9.99999996e-13);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat40) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_26) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat16) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat16 = u_xlat16 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat16) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat16 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat5.xy = vec2(u_xlat16) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat16) + u_xlat3.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = vec3(u_xlat16) * u_xlat6.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat41 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat41 = inversesqrt(u_xlat41);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat41) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat15.x = log2(u_xlat16);
        u_xlat15.xy = u_xlat15.xx * vec2(260.0, 40.0);
        u_xlat15.xy = exp2(u_xlat15.xy);
        u_xlat15.xy = u_xlat15.xy * vec2(0.899999976, 0.0900000036);
        u_xlat15.x = u_xlat15.y + u_xlat15.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat15.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat15.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat15.x = max(u_xlat15.x, 0.0299999993);
        u_xlat15.x = min(u_xlat15.x, 0.800000012);
        u_xlat3.x = u_xlat15.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat4.x = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat4.x = u_xlat4.x * u_xlat16 + _LightShadowData.x;
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz * u_xlat4.xxx + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = u_xlat4.xxx * _LightColor0.xyz;
    u_xlat16_11.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = u_xlat16_10.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_11.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat39) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat39 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat39);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb39 = _Fade<0.999000013;
    if(u_xlatb39){
        u_xlat28.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat28.xyxx, (-u_xlat28.xyxx)).xy;
        u_xlat28.xy = fract(u_xlat28.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat28;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat28.x : (-u_xlat28.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat28.y : (-u_xlat28.y);
            u_xlat28 = hlslcc_movcTemp;
        }
        u_xlat28.xy = u_xlat28.xy * vec2(4.0, 4.0);
        u_xlati28.xy = ivec2(u_xlat28.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati28.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati28.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati28.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = (-u_xlat39) * 0.0625 + _Fade;
        u_xlatb39 = u_xlat39<0.0;
        if(u_xlatb39){discard;}
    }
    u_xlatb39 = 1.0<_RetroColorLevels;
    if(u_xlatb39){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb28.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb28.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb28.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = u_xlat39 * 0.0625 + -0.5;
        u_xlat39 = u_xlat39 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat39);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
"// 12234 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "LIGHTPROBE_SH" "SHADOWS_SCREEN" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
vec3 u_xlat3;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
float u_xlat6;
float u_xlat18;
bool u_xlatb18;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat6 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat6;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat1.zzz + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat18 = max(abs(u_xlat2.z), 0.25);
    u_xlat18 = u_xlat18 * _RetroSnap;
    u_xlat2.xy = u_xlat2.xy / vec2(u_xlat18);
    u_xlat2.xy = roundEven(u_xlat2.xy);
    u_xlat2.xy = vec2(u_xlat18) * u_xlat2.xy;
    u_xlat3.xyz = u_xlat2.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat2.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat2.xxx + u_xlat3.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat2.zzz + u_xlat2.xyw;
    u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb18 = 0.0<_RetroSnap;
    u_xlat1.xyz = (bool(u_xlatb18)) ? u_xlat2.xyz : u_xlat1.xyz;
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat2;
    vs_TEXCOORD6.xyz = (-u_xlat1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat1 = u_xlat2 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat2.xyz = vec3(u_xlat18) * u_xlat2.xyz;
    u_xlat18 = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat18 = clamp(u_xlat18, 0.0, 1.0);
    u_xlat3.xyz = vec3(u_xlat18) * _LightColor0.xyz;
    vs_TEXCOORD1.xyz = u_xlat3.xyz;
    u_xlat16_4.x = u_xlat2.y * u_xlat2.y;
    u_xlat16_4.x = u_xlat2.x * u_xlat2.x + (-u_xlat16_4.x);
    u_xlat16_3 = u_xlat2.yzzx * u_xlat2.xyzz;
    u_xlat16_5.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_5.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_5.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_4.xyz = unity_SHC.xyz * u_xlat16_4.xxx + u_xlat16_5.xyz;
    u_xlat2.w = 1.0;
    u_xlat16_5.x = dot(unity_SHAr, u_xlat2);
    u_xlat16_5.y = dot(unity_SHAg, u_xlat2);
    u_xlat16_5.z = dot(unity_SHAb, u_xlat2);
    vs_TEXCOORD7.xyz = u_xlat2.xyz;
    vs_TEXCOORD2.xyz = u_xlat16_4.xyz + u_xlat16_5.xyz;
    u_xlat18 = u_xlat1.y * _ProjectionParams.x;
    u_xlat2.w = u_xlat18 * 0.5;
    u_xlat2.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD3.zw = u_xlat1.zw;
    vs_TEXCOORD3.xy = u_xlat2.zz + u_xlat2.xw;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD8 = in_COLOR0.x;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
UNITY_LOCATION(3) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(4) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
mediump vec3 u_xlat16_11;
vec2 u_xlat15;
float u_xlat16;
mediump float u_xlat16_26;
vec2 u_xlat28;
ivec2 u_xlati28;
bvec2 u_xlatb28;
vec2 u_xlat32;
float u_xlat36;
mediump float u_xlat16_37;
float u_xlat39;
bool u_xlatb39;
float u_xlat40;
float u_xlat41;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat0.xyz = vec3(u_xlat36) * u_xlat0.xyz;
    u_xlat36 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat3.xyz = vec3(u_xlat36) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat36) + _WorldSpaceLightPos0.xyz;
    u_xlat36 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat4.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat36 = log2(u_xlat36);
    u_xlat36 = u_xlat36 * 10.0;
    u_xlat36 = exp2(u_xlat36);
    u_xlat36 = u_xlat36 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat39 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat39 * u_xlat39;
    u_xlat39 = u_xlat39 * u_xlat4.x;
    u_xlat39 = u_xlat39 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_37 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_37 = min(u_xlat16_37, 1.0);
        u_xlat16_37 = (-u_xlat16_37) + 1.0;
        u_xlat16_26 = sqrt(u_xlat16_37);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat16 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat16;
        u_xlat16 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat40 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat5.xyz = vec3(u_xlat40) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat32.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat32.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat32.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat40 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat41 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat40 = max(u_xlat40, u_xlat41);
        u_xlat40 = max(u_xlat40, 9.99999996e-13);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat40) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_26) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat16) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat16 = u_xlat16 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat16) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat16 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat5.xy = vec2(u_xlat16) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat16) + u_xlat3.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = vec3(u_xlat16) * u_xlat6.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat41 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat41 = inversesqrt(u_xlat41);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat41) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat15.x = log2(u_xlat16);
        u_xlat15.xy = u_xlat15.xx * vec2(260.0, 40.0);
        u_xlat15.xy = exp2(u_xlat15.xy);
        u_xlat15.xy = u_xlat15.xy * vec2(0.899999976, 0.0900000036);
        u_xlat15.x = u_xlat15.y + u_xlat15.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat15.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat15.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat15.x = max(u_xlat15.x, 0.0299999993);
        u_xlat15.x = min(u_xlat15.x, 0.800000012);
        u_xlat3.x = u_xlat15.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat4.x = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat4.x = u_xlat4.x * u_xlat16 + _LightShadowData.x;
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz * u_xlat4.xxx + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = u_xlat4.xxx * _LightColor0.xyz;
    u_xlat16_11.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = u_xlat16_10.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_11.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat39) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat39 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat39);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb39 = _Fade<0.999000013;
    if(u_xlatb39){
        u_xlat28.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat28.xyxx, (-u_xlat28.xyxx)).xy;
        u_xlat28.xy = fract(u_xlat28.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat28;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat28.x : (-u_xlat28.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat28.y : (-u_xlat28.y);
            u_xlat28 = hlslcc_movcTemp;
        }
        u_xlat28.xy = u_xlat28.xy * vec2(4.0, 4.0);
        u_xlati28.xy = ivec2(u_xlat28.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati28.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati28.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati28.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = (-u_xlat39) * 0.0625 + _Fade;
        u_xlatb39 = u_xlat39<0.0;
        if(u_xlatb39){discard;}
    }
    u_xlatb39 = 1.0<_RetroColorLevels;
    if(u_xlatb39){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb28.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb28.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb28.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = u_xlat39 * 0.0625 + -0.5;
        u_xlat39 = u_xlat39 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat39);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "LIGHTPROBE_SH" "SHADOWS_SCREEN" }
"// 11887 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec3 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
vec4 u_xlat4;
mediump vec3 u_xlat16_4;
mediump vec4 u_xlat16_5;
mediump vec3 u_xlat16_6;
vec4 u_xlat7;
float u_xlat8;
float u_xlat24;
int u_xlati24;
uint u_xlatu24;
bool u_xlatb24;
float u_xlat25;
mediump float u_xlat16_28;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat8 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat8;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlatb24 = 0.0<_RetroSnap;
    if(u_xlatb24){
        u_xlati24 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 1)].xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati24].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 2)].xyz * u_xlat1.zzz + u_xlat2.xyz;
        u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 3)].xyz;
        u_xlat25 = max(abs(u_xlat2.z), 0.25);
        u_xlat25 = u_xlat25 * _RetroSnap;
        u_xlat2.xy = u_xlat2.xy / vec2(u_xlat25);
        u_xlat2.xy = roundEven(u_xlat2.xy);
        u_xlat2.xy = vec2(u_xlat25) * u_xlat2.xy;
        u_xlat3.xyz = u_xlat2.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 1)].xyz;
        u_xlat2.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati24].xyz * u_xlat2.xxx + u_xlat3.xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 2)].xyz * u_xlat2.zzz + u_xlat2.xyw;
        u_xlat1.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 3)].xyz;
    }
    u_xlati24 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati24] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 2)] * u_xlat1.zzzz + u_xlat2;
    u_xlat2 = u_xlat2 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 3)];
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat24 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat3.xyz = vec3(u_xlat24) * u_xlat3.xyz;
    u_xlatu24 = gl_ViewID_OVR;
    vs_TEXCOORD6.xyz = (-u_xlat1.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu24)].xyz;
    u_xlat24 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat1.xyz = vec3(u_xlat24) * _LightColor0.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_4.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_4.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_4.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_5 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_5);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_5);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_5);
    u_xlat16_28 = u_xlat3.y * u_xlat3.y;
    u_xlat16_28 = u_xlat3.x * u_xlat3.x + (-u_xlat16_28);
    u_xlat16_5.xyz = unity_SHC.xyz * vec3(u_xlat16_28) + u_xlat16_6.xyz;
    vs_TEXCOORD2.xyz = u_xlat16_4.xyz + u_xlat16_5.xyz;
    u_xlat7.xz = u_xlat2.xw * vec2(0.5, 0.5);
    u_xlat24 = u_xlat2.y * _ProjectionParams.x;
    u_xlat7.w = u_xlat24 * 0.5;
    vs_TEXCOORD3.xy = u_xlat7.zz + u_xlat7.xw;
    u_xlat4 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat4 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat4;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat4;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat4 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat4;
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat4;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat4;
    gl_Position = u_xlat2;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat1.xyz;
    vs_TEXCOORD3.zw = u_xlat2.zw;
    vs_TEXCOORD7.xyz = u_xlat3.xyz;
    vs_TEXCOORD8 = in_COLOR0.x;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
UNITY_LOCATION(3) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(4) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
mediump vec3 u_xlat16_11;
vec2 u_xlat15;
float u_xlat16;
mediump float u_xlat16_26;
vec2 u_xlat28;
ivec2 u_xlati28;
bvec2 u_xlatb28;
vec2 u_xlat32;
float u_xlat36;
mediump float u_xlat16_37;
float u_xlat39;
bool u_xlatb39;
float u_xlat40;
float u_xlat41;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat0.xyz = vec3(u_xlat36) * u_xlat0.xyz;
    u_xlat36 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat3.xyz = vec3(u_xlat36) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat36) + _WorldSpaceLightPos0.xyz;
    u_xlat36 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat4.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat36 = log2(u_xlat36);
    u_xlat36 = u_xlat36 * 10.0;
    u_xlat36 = exp2(u_xlat36);
    u_xlat36 = u_xlat36 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat39 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat39 * u_xlat39;
    u_xlat39 = u_xlat39 * u_xlat4.x;
    u_xlat39 = u_xlat39 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_37 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_37 = min(u_xlat16_37, 1.0);
        u_xlat16_37 = (-u_xlat16_37) + 1.0;
        u_xlat16_26 = sqrt(u_xlat16_37);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat16 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat16;
        u_xlat16 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat40 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat5.xyz = vec3(u_xlat40) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat32.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat32.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat32.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat40 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat41 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat40 = max(u_xlat40, u_xlat41);
        u_xlat40 = max(u_xlat40, 9.99999996e-13);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat40) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_26) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat16) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat16 = u_xlat16 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat16) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat16 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat5.xy = vec2(u_xlat16) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat16) + u_xlat3.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = vec3(u_xlat16) * u_xlat6.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat41 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat41 = inversesqrt(u_xlat41);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat41) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat15.x = log2(u_xlat16);
        u_xlat15.xy = u_xlat15.xx * vec2(260.0, 40.0);
        u_xlat15.xy = exp2(u_xlat15.xy);
        u_xlat15.xy = u_xlat15.xy * vec2(0.899999976, 0.0900000036);
        u_xlat15.x = u_xlat15.y + u_xlat15.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat15.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat15.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat15.x = max(u_xlat15.x, 0.0299999993);
        u_xlat15.x = min(u_xlat15.x, 0.800000012);
        u_xlat3.x = u_xlat15.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat4.x = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat4.x = u_xlat4.x * u_xlat16 + _LightShadowData.x;
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz * u_xlat4.xxx + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = u_xlat4.xxx * _LightColor0.xyz;
    u_xlat16_11.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = u_xlat16_10.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_11.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat39) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat39 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat39);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb39 = _Fade<0.999000013;
    if(u_xlatb39){
        u_xlat28.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat28.xyxx, (-u_xlat28.xyxx)).xy;
        u_xlat28.xy = fract(u_xlat28.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat28;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat28.x : (-u_xlat28.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat28.y : (-u_xlat28.y);
            u_xlat28 = hlslcc_movcTemp;
        }
        u_xlat28.xy = u_xlat28.xy * vec2(4.0, 4.0);
        u_xlati28.xy = ivec2(u_xlat28.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati28.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati28.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati28.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = (-u_xlat39) * 0.0625 + _Fade;
        u_xlatb39 = u_xlat39<0.0;
        if(u_xlatb39){discard;}
    }
    u_xlatb39 = 1.0<_RetroColorLevels;
    if(u_xlatb39){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb28.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb28.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb28.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = u_xlat39 * 0.0625 + -0.5;
        u_xlat39 = u_xlat39 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat39);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
"// 12234 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "VERTEXLIGHT_ON" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
mediump vec3 u_xlat16_5;
vec4 u_xlat6;
float u_xlat7;
float u_xlat21;
bool u_xlatb21;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat7 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat7;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyw = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat0.xyw;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat21 = max(abs(u_xlat1.z), 0.25);
    u_xlat21 = u_xlat21 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat21);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat21) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb21)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat21 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat21 = inversesqrt(u_xlat21);
    u_xlat2.xyz = vec3(u_xlat21) * u_xlat2.xyz;
    u_xlat21 = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat3.xyz = vec3(u_xlat21) * _LightColor0.xyz;
    vs_TEXCOORD1.xyz = u_xlat3.xyz;
    u_xlat16_4.x = u_xlat2.y * u_xlat2.y;
    u_xlat16_4.x = u_xlat2.x * u_xlat2.x + (-u_xlat16_4.x);
    u_xlat16_3 = u_xlat2.yzzx * u_xlat2.xyzz;
    u_xlat16_5.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_5.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_5.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_4.xyz = unity_SHC.xyz * u_xlat16_4.xxx + u_xlat16_5.xyz;
    u_xlat2.w = 1.0;
    u_xlat16_5.x = dot(unity_SHAr, u_xlat2);
    u_xlat16_5.y = dot(unity_SHAg, u_xlat2);
    u_xlat16_5.z = dot(unity_SHAb, u_xlat2);
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_5.xyz;
    u_xlat3 = (-u_xlat0.xxxx) + unity_4LightPosX0;
    u_xlat5 = (-u_xlat0.yyyy) + unity_4LightPosY0;
    u_xlat6 = u_xlat2.yyyy * u_xlat5;
    u_xlat5 = u_xlat5 * u_xlat5;
    u_xlat5 = u_xlat3 * u_xlat3 + u_xlat5;
    u_xlat3 = u_xlat3 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = (-u_xlat0.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD6.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat0 = u_xlat6 * u_xlat2.zzzz + u_xlat3;
    u_xlat3 = u_xlat6 * u_xlat6 + u_xlat5;
    u_xlat3 = max(u_xlat3, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    vs_TEXCOORD7.xyz = u_xlat2.xyz;
    u_xlat2 = inversesqrt(u_xlat3);
    u_xlat3 = u_xlat3 * unity_4LightAtten0 + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = vec4(1.0, 1.0, 1.0, 1.0) / u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat2;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat3 * u_xlat0;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = u_xlat0.xyz + u_xlat16_4.xyz;
    vs_TEXCOORD2.xyz = u_xlat0.xyz;
    u_xlat0.x = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat0.x * 0.5;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD3.zw = u_xlat1.zw;
    vs_TEXCOORD3.xy = u_xlat0.zz + u_xlat0.xw;
    vs_TEXCOORD8 = in_COLOR0.x;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
in highp  vec2 vs_TEXCOORD0;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
vec2 u_xlat14;
float u_xlat15;
mediump float u_xlat16_24;
vec2 u_xlat26;
ivec2 u_xlati26;
bvec2 u_xlatb26;
vec2 u_xlat30;
float u_xlat33;
mediump float u_xlat16_34;
float u_xlat36;
bool u_xlatb36;
float u_xlat37;
float u_xlat38;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat0.xyz = vec3(u_xlat33) * u_xlat0.xyz;
    u_xlat33 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat3.xyz = vec3(u_xlat33) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat33) + _WorldSpaceLightPos0.xyz;
    u_xlat33 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat4.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat33 = clamp(u_xlat33, 0.0, 1.0);
    u_xlat33 = log2(u_xlat33);
    u_xlat33 = u_xlat33 * 10.0;
    u_xlat33 = exp2(u_xlat33);
    u_xlat33 = u_xlat33 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat36 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat36 * u_xlat36;
    u_xlat36 = u_xlat36 * u_xlat4.x;
    u_xlat36 = u_xlat36 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_34 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_34 = min(u_xlat16_34, 1.0);
        u_xlat16_34 = (-u_xlat16_34) + 1.0;
        u_xlat16_24 = sqrt(u_xlat16_34);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat15 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat15;
        u_xlat15 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat37 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat5.xyz = vec3(u_xlat37) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat30.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat30.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat30.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat37 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat38 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat37 = max(u_xlat37, u_xlat38);
        u_xlat37 = max(u_xlat37, 9.99999996e-13);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat37) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_24) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat15) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat15 = u_xlat15 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat15) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat15 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat5.xy = vec2(u_xlat15) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat15) + u_xlat3.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = vec3(u_xlat15) * u_xlat6.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat38 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat38 = inversesqrt(u_xlat38);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat38) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat14.x = log2(u_xlat15);
        u_xlat14.xy = u_xlat14.xx * vec2(260.0, 40.0);
        u_xlat14.xy = exp2(u_xlat14.xy);
        u_xlat14.xy = u_xlat14.xy * vec2(0.899999976, 0.0900000036);
        u_xlat14.x = u_xlat14.y + u_xlat14.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat14.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat14.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat14.x = max(u_xlat14.x, 0.0299999993);
        u_xlat14.x = min(u_xlat14.x, 0.800000012);
        u_xlat3.x = u_xlat14.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = _LightColor0.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_10.xyz;
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat36 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat36);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb36 = _Fade<0.999000013;
    if(u_xlatb36){
        u_xlat26.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat26.xyxx, (-u_xlat26.xyxx)).xy;
        u_xlat26.xy = fract(u_xlat26.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat26;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat26.x : (-u_xlat26.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat26.y : (-u_xlat26.y);
            u_xlat26 = hlslcc_movcTemp;
        }
        u_xlat26.xy = u_xlat26.xy * vec2(4.0, 4.0);
        u_xlati26.xy = ivec2(u_xlat26.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati26.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati26.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati26.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = (-u_xlat36) * 0.0625 + _Fade;
        u_xlatb36 = u_xlat36<0.0;
        if(u_xlatb36){discard;}
    }
    u_xlatb36 = 1.0<_RetroColorLevels;
    if(u_xlatb36){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb26.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb26.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb26.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = u_xlat36 * 0.0625 + -0.5;
        u_xlat36 = u_xlat36 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat36);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "VERTEXLIGHT_ON" }
"// 12263 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
vec3 u_xlat3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
mediump vec4 u_xlat16_5;
vec4 u_xlat6;
mediump vec3 u_xlat16_6;
vec4 u_xlat7;
float u_xlat8;
float u_xlat24;
int u_xlati24;
uint u_xlatu24;
bool u_xlatb24;
float u_xlat25;
mediump float u_xlat16_28;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat8 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat8;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyw = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat0.xyw;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb24 = 0.0<_RetroSnap;
    if(u_xlatb24){
        u_xlati24 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati24].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 3)].xyz;
        u_xlat25 = max(abs(u_xlat1.z), 0.25);
        u_xlat25 = u_xlat25 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat25);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat25) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati24].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 3)].xyz;
    }
    u_xlati24 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati24] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 3)];
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat24 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat2.xyz = vec3(u_xlat24) * u_xlat2.xyz;
    u_xlatu24 = gl_ViewID_OVR;
    vs_TEXCOORD6.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu24)].xyz;
    u_xlat24 = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat3.xyz = vec3(u_xlat24) * _LightColor0.xyz;
    u_xlat2.w = 1.0;
    u_xlat16_4.x = dot(unity_SHAr, u_xlat2);
    u_xlat16_4.y = dot(unity_SHAg, u_xlat2);
    u_xlat16_4.z = dot(unity_SHAb, u_xlat2);
    u_xlat16_5 = u_xlat2.yzzx * u_xlat2.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_5);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_5);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_5);
    u_xlat16_28 = u_xlat2.y * u_xlat2.y;
    u_xlat16_28 = u_xlat2.x * u_xlat2.x + (-u_xlat16_28);
    u_xlat16_5.xyz = unity_SHC.xyz * vec3(u_xlat16_28) + u_xlat16_6.xyz;
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_5.xyz;
    u_xlat5 = (-u_xlat0.xxxx) + unity_4LightPosX0;
    u_xlat6 = (-u_xlat0.yyyy) + unity_4LightPosY0;
    u_xlat0 = (-u_xlat0.zzzz) + unity_4LightPosZ0;
    u_xlat7 = u_xlat6 * u_xlat6;
    u_xlat7 = u_xlat5 * u_xlat5 + u_xlat7;
    u_xlat7 = u_xlat0 * u_xlat0 + u_xlat7;
    u_xlat7 = max(u_xlat7, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * u_xlat6;
    u_xlat5 = u_xlat5 * u_xlat2.xxxx + u_xlat6;
    u_xlat0 = u_xlat0 * u_xlat2.zzzz + u_xlat5;
    u_xlat5 = inversesqrt(u_xlat7);
    u_xlat0 = u_xlat0 * u_xlat5;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat5 = u_xlat7 * unity_4LightAtten0 + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = vec4(1.0, 1.0, 1.0, 1.0) / u_xlat5;
    u_xlat0 = u_xlat0 * u_xlat5;
    u_xlat7.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat7.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat7.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat7.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = u_xlat0.xyz + u_xlat16_4.xyz;
    u_xlat7.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat24 = u_xlat1.y * _ProjectionParams.x;
    u_xlat7.w = u_xlat24 * 0.5;
    vs_TEXCOORD3.xy = u_xlat7.zz + u_xlat7.xw;
    gl_Position = u_xlat1;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat3.xyz;
    vs_TEXCOORD2.xyz = u_xlat0.xyz;
    vs_TEXCOORD3.zw = u_xlat1.zw;
    vs_TEXCOORD7.xyz = u_xlat2.xyz;
    vs_TEXCOORD8 = in_COLOR0.x;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
in highp  vec2 vs_TEXCOORD0;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
vec2 u_xlat14;
float u_xlat15;
mediump float u_xlat16_24;
vec2 u_xlat26;
ivec2 u_xlati26;
bvec2 u_xlatb26;
vec2 u_xlat30;
float u_xlat33;
mediump float u_xlat16_34;
float u_xlat36;
bool u_xlatb36;
float u_xlat37;
float u_xlat38;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat0.xyz = vec3(u_xlat33) * u_xlat0.xyz;
    u_xlat33 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat3.xyz = vec3(u_xlat33) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat33) + _WorldSpaceLightPos0.xyz;
    u_xlat33 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat4.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat33 = clamp(u_xlat33, 0.0, 1.0);
    u_xlat33 = log2(u_xlat33);
    u_xlat33 = u_xlat33 * 10.0;
    u_xlat33 = exp2(u_xlat33);
    u_xlat33 = u_xlat33 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat36 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat36 * u_xlat36;
    u_xlat36 = u_xlat36 * u_xlat4.x;
    u_xlat36 = u_xlat36 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_34 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_34 = min(u_xlat16_34, 1.0);
        u_xlat16_34 = (-u_xlat16_34) + 1.0;
        u_xlat16_24 = sqrt(u_xlat16_34);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat15 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat15;
        u_xlat15 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat37 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat5.xyz = vec3(u_xlat37) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat30.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat30.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat30.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat37 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat38 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat37 = max(u_xlat37, u_xlat38);
        u_xlat37 = max(u_xlat37, 9.99999996e-13);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat37) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_24) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat15) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat15 = u_xlat15 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat15) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat15 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat5.xy = vec2(u_xlat15) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat15) + u_xlat3.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = vec3(u_xlat15) * u_xlat6.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat38 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat38 = inversesqrt(u_xlat38);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat38) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat14.x = log2(u_xlat15);
        u_xlat14.xy = u_xlat14.xx * vec2(260.0, 40.0);
        u_xlat14.xy = exp2(u_xlat14.xy);
        u_xlat14.xy = u_xlat14.xy * vec2(0.899999976, 0.0900000036);
        u_xlat14.x = u_xlat14.y + u_xlat14.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat14.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat14.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat14.x = max(u_xlat14.x, 0.0299999993);
        u_xlat14.x = min(u_xlat14.x, 0.800000012);
        u_xlat3.x = u_xlat14.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = _LightColor0.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_10.xyz;
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat36 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat36);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb36 = _Fade<0.999000013;
    if(u_xlatb36){
        u_xlat26.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat26.xyxx, (-u_xlat26.xyxx)).xy;
        u_xlat26.xy = fract(u_xlat26.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat26;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat26.x : (-u_xlat26.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat26.y : (-u_xlat26.y);
            u_xlat26 = hlslcc_movcTemp;
        }
        u_xlat26.xy = u_xlat26.xy * vec2(4.0, 4.0);
        u_xlati26.xy = ivec2(u_xlat26.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati26.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati26.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati26.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = (-u_xlat36) * 0.0625 + _Fade;
        u_xlatb36 = u_xlat36<0.0;
        if(u_xlatb36){discard;}
    }
    u_xlatb36 = 1.0<_RetroColorLevels;
    if(u_xlatb36){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb26.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb26.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb26.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = u_xlat36 * 0.0625 + -0.5;
        u_xlat36 = u_xlat36 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat36);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
"// 12579 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "VERTEXLIGHT_ON" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
mediump vec3 u_xlat16_5;
vec4 u_xlat6;
float u_xlat7;
float u_xlat21;
bool u_xlatb21;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat7 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat7;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyw = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat0.xyw;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat21 = max(abs(u_xlat1.z), 0.25);
    u_xlat21 = u_xlat21 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat21);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat21) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb21)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat21 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat21 = inversesqrt(u_xlat21);
    u_xlat2.xyz = vec3(u_xlat21) * u_xlat2.xyz;
    u_xlat21 = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat3.xyz = vec3(u_xlat21) * _LightColor0.xyz;
    vs_TEXCOORD1.xyz = u_xlat3.xyz;
    u_xlat16_4.x = u_xlat2.y * u_xlat2.y;
    u_xlat16_4.x = u_xlat2.x * u_xlat2.x + (-u_xlat16_4.x);
    u_xlat16_3 = u_xlat2.yzzx * u_xlat2.xyzz;
    u_xlat16_5.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_5.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_5.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_4.xyz = unity_SHC.xyz * u_xlat16_4.xxx + u_xlat16_5.xyz;
    u_xlat2.w = 1.0;
    u_xlat16_5.x = dot(unity_SHAr, u_xlat2);
    u_xlat16_5.y = dot(unity_SHAg, u_xlat2);
    u_xlat16_5.z = dot(unity_SHAb, u_xlat2);
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_5.xyz;
    u_xlat3 = (-u_xlat0.xxxx) + unity_4LightPosX0;
    u_xlat5 = (-u_xlat0.yyyy) + unity_4LightPosY0;
    u_xlat6 = u_xlat2.yyyy * u_xlat5;
    u_xlat5 = u_xlat5 * u_xlat5;
    u_xlat5 = u_xlat3 * u_xlat3 + u_xlat5;
    u_xlat3 = u_xlat3 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = (-u_xlat0.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD6.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat0 = u_xlat6 * u_xlat2.zzzz + u_xlat3;
    u_xlat3 = u_xlat6 * u_xlat6 + u_xlat5;
    u_xlat3 = max(u_xlat3, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    vs_TEXCOORD7.xyz = u_xlat2.xyz;
    u_xlat2 = inversesqrt(u_xlat3);
    u_xlat3 = u_xlat3 * unity_4LightAtten0 + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = vec4(1.0, 1.0, 1.0, 1.0) / u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat2;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat3 * u_xlat0;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = u_xlat0.xyz + u_xlat16_4.xyz;
    vs_TEXCOORD2.xyz = u_xlat0.xyz;
    u_xlat0.x = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat0.x * 0.5;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD3.zw = u_xlat1.zw;
    vs_TEXCOORD3.xy = u_xlat0.zz + u_xlat0.xw;
    vs_TEXCOORD8 = in_COLOR0.x;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
in highp  vec2 vs_TEXCOORD0;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
vec2 u_xlat14;
float u_xlat15;
mediump float u_xlat16_24;
vec2 u_xlat26;
ivec2 u_xlati26;
bvec2 u_xlatb26;
vec2 u_xlat30;
float u_xlat33;
mediump float u_xlat16_34;
float u_xlat36;
bool u_xlatb36;
float u_xlat37;
float u_xlat38;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat0.xyz = vec3(u_xlat33) * u_xlat0.xyz;
    u_xlat33 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat3.xyz = vec3(u_xlat33) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat33) + _WorldSpaceLightPos0.xyz;
    u_xlat33 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat4.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat33 = clamp(u_xlat33, 0.0, 1.0);
    u_xlat33 = log2(u_xlat33);
    u_xlat33 = u_xlat33 * 10.0;
    u_xlat33 = exp2(u_xlat33);
    u_xlat33 = u_xlat33 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat36 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat36 * u_xlat36;
    u_xlat36 = u_xlat36 * u_xlat4.x;
    u_xlat36 = u_xlat36 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_34 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_34 = min(u_xlat16_34, 1.0);
        u_xlat16_34 = (-u_xlat16_34) + 1.0;
        u_xlat16_24 = sqrt(u_xlat16_34);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat15 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat15;
        u_xlat15 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat37 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat5.xyz = vec3(u_xlat37) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat30.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat30.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat30.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat37 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat38 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat37 = max(u_xlat37, u_xlat38);
        u_xlat37 = max(u_xlat37, 9.99999996e-13);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat37) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_24) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat15) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat15 = u_xlat15 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat15) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat15 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat5.xy = vec2(u_xlat15) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat15) + u_xlat3.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = vec3(u_xlat15) * u_xlat6.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat38 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat38 = inversesqrt(u_xlat38);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat38) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat14.x = log2(u_xlat15);
        u_xlat14.xy = u_xlat14.xx * vec2(260.0, 40.0);
        u_xlat14.xy = exp2(u_xlat14.xy);
        u_xlat14.xy = u_xlat14.xy * vec2(0.899999976, 0.0900000036);
        u_xlat14.x = u_xlat14.y + u_xlat14.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat14.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat14.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat14.x = max(u_xlat14.x, 0.0299999993);
        u_xlat14.x = min(u_xlat14.x, 0.800000012);
        u_xlat3.x = u_xlat14.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = _LightColor0.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_10.xyz;
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat36 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat36);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb36 = _Fade<0.999000013;
    if(u_xlatb36){
        u_xlat26.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat26.xyxx, (-u_xlat26.xyxx)).xy;
        u_xlat26.xy = fract(u_xlat26.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat26;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat26.x : (-u_xlat26.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat26.y : (-u_xlat26.y);
            u_xlat26 = hlslcc_movcTemp;
        }
        u_xlat26.xy = u_xlat26.xy * vec2(4.0, 4.0);
        u_xlati26.xy = ivec2(u_xlat26.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati26.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati26.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati26.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = (-u_xlat36) * 0.0625 + _Fade;
        u_xlatb36 = u_xlat36<0.0;
        if(u_xlatb36){discard;}
    }
    u_xlatb36 = 1.0<_RetroColorLevels;
    if(u_xlatb36){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb26.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb26.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb26.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = u_xlat36 * 0.0625 + -0.5;
        u_xlat36 = u_xlat36 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat36);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "VERTEXLIGHT_ON" }
"// 12263 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
vec3 u_xlat3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
mediump vec4 u_xlat16_5;
vec4 u_xlat6;
mediump vec3 u_xlat16_6;
vec4 u_xlat7;
float u_xlat8;
float u_xlat24;
int u_xlati24;
uint u_xlatu24;
bool u_xlatb24;
float u_xlat25;
mediump float u_xlat16_28;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat8 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat8;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyw = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat0.xyw;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb24 = 0.0<_RetroSnap;
    if(u_xlatb24){
        u_xlati24 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati24].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 3)].xyz;
        u_xlat25 = max(abs(u_xlat1.z), 0.25);
        u_xlat25 = u_xlat25 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat25);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat25) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati24].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 3)].xyz;
    }
    u_xlati24 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati24] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 3)];
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat24 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat2.xyz = vec3(u_xlat24) * u_xlat2.xyz;
    u_xlatu24 = gl_ViewID_OVR;
    vs_TEXCOORD6.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu24)].xyz;
    u_xlat24 = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat3.xyz = vec3(u_xlat24) * _LightColor0.xyz;
    u_xlat2.w = 1.0;
    u_xlat16_4.x = dot(unity_SHAr, u_xlat2);
    u_xlat16_4.y = dot(unity_SHAg, u_xlat2);
    u_xlat16_4.z = dot(unity_SHAb, u_xlat2);
    u_xlat16_5 = u_xlat2.yzzx * u_xlat2.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_5);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_5);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_5);
    u_xlat16_28 = u_xlat2.y * u_xlat2.y;
    u_xlat16_28 = u_xlat2.x * u_xlat2.x + (-u_xlat16_28);
    u_xlat16_5.xyz = unity_SHC.xyz * vec3(u_xlat16_28) + u_xlat16_6.xyz;
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_5.xyz;
    u_xlat5 = (-u_xlat0.xxxx) + unity_4LightPosX0;
    u_xlat6 = (-u_xlat0.yyyy) + unity_4LightPosY0;
    u_xlat0 = (-u_xlat0.zzzz) + unity_4LightPosZ0;
    u_xlat7 = u_xlat6 * u_xlat6;
    u_xlat7 = u_xlat5 * u_xlat5 + u_xlat7;
    u_xlat7 = u_xlat0 * u_xlat0 + u_xlat7;
    u_xlat7 = max(u_xlat7, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * u_xlat6;
    u_xlat5 = u_xlat5 * u_xlat2.xxxx + u_xlat6;
    u_xlat0 = u_xlat0 * u_xlat2.zzzz + u_xlat5;
    u_xlat5 = inversesqrt(u_xlat7);
    u_xlat0 = u_xlat0 * u_xlat5;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat5 = u_xlat7 * unity_4LightAtten0 + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = vec4(1.0, 1.0, 1.0, 1.0) / u_xlat5;
    u_xlat0 = u_xlat0 * u_xlat5;
    u_xlat7.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat7.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat7.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat7.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = u_xlat0.xyz + u_xlat16_4.xyz;
    u_xlat7.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat24 = u_xlat1.y * _ProjectionParams.x;
    u_xlat7.w = u_xlat24 * 0.5;
    vs_TEXCOORD3.xy = u_xlat7.zz + u_xlat7.xw;
    gl_Position = u_xlat1;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat3.xyz;
    vs_TEXCOORD2.xyz = u_xlat0.xyz;
    vs_TEXCOORD3.zw = u_xlat1.zw;
    vs_TEXCOORD7.xyz = u_xlat2.xyz;
    vs_TEXCOORD8 = in_COLOR0.x;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
in highp  vec2 vs_TEXCOORD0;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
vec2 u_xlat14;
float u_xlat15;
mediump float u_xlat16_24;
vec2 u_xlat26;
ivec2 u_xlati26;
bvec2 u_xlatb26;
vec2 u_xlat30;
float u_xlat33;
mediump float u_xlat16_34;
float u_xlat36;
bool u_xlatb36;
float u_xlat37;
float u_xlat38;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat0.xyz = vec3(u_xlat33) * u_xlat0.xyz;
    u_xlat33 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat3.xyz = vec3(u_xlat33) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat33) + _WorldSpaceLightPos0.xyz;
    u_xlat33 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat4.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat33 = clamp(u_xlat33, 0.0, 1.0);
    u_xlat33 = log2(u_xlat33);
    u_xlat33 = u_xlat33 * 10.0;
    u_xlat33 = exp2(u_xlat33);
    u_xlat33 = u_xlat33 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat36 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat36 * u_xlat36;
    u_xlat36 = u_xlat36 * u_xlat4.x;
    u_xlat36 = u_xlat36 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_34 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_34 = min(u_xlat16_34, 1.0);
        u_xlat16_34 = (-u_xlat16_34) + 1.0;
        u_xlat16_24 = sqrt(u_xlat16_34);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat15 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat15;
        u_xlat15 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat37 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat5.xyz = vec3(u_xlat37) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat30.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat30.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat30.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat37 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat38 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat37 = max(u_xlat37, u_xlat38);
        u_xlat37 = max(u_xlat37, 9.99999996e-13);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat37) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_24) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat15) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat15 = u_xlat15 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat15) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat15 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat5.xy = vec2(u_xlat15) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat15) + u_xlat3.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = vec3(u_xlat15) * u_xlat6.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat38 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat38 = inversesqrt(u_xlat38);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat38) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat14.x = log2(u_xlat15);
        u_xlat14.xy = u_xlat14.xx * vec2(260.0, 40.0);
        u_xlat14.xy = exp2(u_xlat14.xy);
        u_xlat14.xy = u_xlat14.xy * vec2(0.899999976, 0.0900000036);
        u_xlat14.x = u_xlat14.y + u_xlat14.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat14.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat14.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat14.x = max(u_xlat14.x, 0.0299999993);
        u_xlat14.x = min(u_xlat14.x, 0.800000012);
        u_xlat3.x = u_xlat14.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = _LightColor0.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_10.xyz;
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat36 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat36);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb36 = _Fade<0.999000013;
    if(u_xlatb36){
        u_xlat26.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat26.xyxx, (-u_xlat26.xyxx)).xy;
        u_xlat26.xy = fract(u_xlat26.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat26;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat26.x : (-u_xlat26.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat26.y : (-u_xlat26.y);
            u_xlat26 = hlslcc_movcTemp;
        }
        u_xlat26.xy = u_xlat26.xy * vec2(4.0, 4.0);
        u_xlati26.xy = ivec2(u_xlat26.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati26.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati26.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati26.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = (-u_xlat36) * 0.0625 + _Fade;
        u_xlatb36 = u_xlat36<0.0;
        if(u_xlatb36){discard;}
    }
    u_xlatb36 = 1.0<_RetroColorLevels;
    if(u_xlatb36){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb26.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb26.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb26.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = u_xlat36 * 0.0625 + -0.5;
        u_xlat36 = u_xlat36 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat36);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
"// 12579 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "VERTEXLIGHT_ON" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
vec4 u_xlat4;
mediump vec4 u_xlat16_4;
mediump vec3 u_xlat16_5;
vec4 u_xlat6;
mediump vec3 u_xlat16_6;
vec4 u_xlat7;
float u_xlat8;
float u_xlat24;
bool u_xlatb24;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat8 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat8;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat1.zzz + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat24 = max(abs(u_xlat2.z), 0.25);
    u_xlat24 = u_xlat24 * _RetroSnap;
    u_xlat2.xy = u_xlat2.xy / vec2(u_xlat24);
    u_xlat2.xy = roundEven(u_xlat2.xy);
    u_xlat2.xy = vec2(u_xlat24) * u_xlat2.xy;
    u_xlat3.xyz = u_xlat2.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat2.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat2.xxx + u_xlat3.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat2.zzz + u_xlat2.xyw;
    u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb24 = 0.0<_RetroSnap;
    u_xlat1.xyz = (bool(u_xlatb24)) ? u_xlat2.xyz : u_xlat1.xyz;
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat2;
    u_xlat2 = u_xlat2 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat2;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat24 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat3.xyz = vec3(u_xlat24) * u_xlat3.xyz;
    u_xlat24 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat4.xyz = vec3(u_xlat24) * _LightColor0.xyz;
    vs_TEXCOORD1.xyz = u_xlat4.xyz;
    u_xlat16_5.x = u_xlat3.y * u_xlat3.y;
    u_xlat16_5.x = u_xlat3.x * u_xlat3.x + (-u_xlat16_5.x);
    u_xlat16_4 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_4);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_4);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_4);
    u_xlat16_5.xyz = unity_SHC.xyz * u_xlat16_5.xxx + u_xlat16_6.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_6.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_6.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_6.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat4 = (-u_xlat1.xxxx) + unity_4LightPosX0;
    u_xlat6 = (-u_xlat1.yyyy) + unity_4LightPosY0;
    u_xlat7 = u_xlat3.yyyy * u_xlat6;
    u_xlat6 = u_xlat6 * u_xlat6;
    u_xlat6 = u_xlat4 * u_xlat4 + u_xlat6;
    u_xlat4 = u_xlat4 * u_xlat3.xxxx + u_xlat7;
    u_xlat7 = (-u_xlat1.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD6.xyz = (-u_xlat1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat1 = u_xlat7 * u_xlat3.zzzz + u_xlat4;
    u_xlat4 = u_xlat7 * u_xlat7 + u_xlat6;
    u_xlat4 = max(u_xlat4, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    vs_TEXCOORD7.xyz = u_xlat3.xyz;
    u_xlat3 = inversesqrt(u_xlat4);
    u_xlat4 = u_xlat4 * unity_4LightAtten0 + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat4 = vec4(1.0, 1.0, 1.0, 1.0) / u_xlat4;
    u_xlat1 = u_xlat1 * u_xlat3;
    u_xlat1 = max(u_xlat1, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat1 = u_xlat4 * u_xlat1;
    u_xlat3.xyz = u_xlat1.yyy * unity_LightColor[1].xyz;
    u_xlat3.xyz = unity_LightColor[0].xyz * u_xlat1.xxx + u_xlat3.xyz;
    u_xlat1.xyz = unity_LightColor[2].xyz * u_xlat1.zzz + u_xlat3.xyz;
    u_xlat1.xyz = unity_LightColor[3].xyz * u_xlat1.www + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + u_xlat16_5.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat24 = u_xlat2.y * _ProjectionParams.x;
    u_xlat1.w = u_xlat24 * 0.5;
    u_xlat1.xz = u_xlat2.xw * vec2(0.5, 0.5);
    vs_TEXCOORD3.zw = u_xlat2.zw;
    vs_TEXCOORD3.xy = u_xlat1.zz + u_xlat1.xw;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD8 = in_COLOR0.x;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
UNITY_LOCATION(3) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(4) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
mediump vec3 u_xlat16_11;
vec2 u_xlat15;
float u_xlat16;
mediump float u_xlat16_26;
vec2 u_xlat28;
ivec2 u_xlati28;
bvec2 u_xlatb28;
vec2 u_xlat32;
float u_xlat36;
mediump float u_xlat16_37;
float u_xlat39;
bool u_xlatb39;
float u_xlat40;
float u_xlat41;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat0.xyz = vec3(u_xlat36) * u_xlat0.xyz;
    u_xlat36 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat3.xyz = vec3(u_xlat36) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat36) + _WorldSpaceLightPos0.xyz;
    u_xlat36 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat4.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat36 = log2(u_xlat36);
    u_xlat36 = u_xlat36 * 10.0;
    u_xlat36 = exp2(u_xlat36);
    u_xlat36 = u_xlat36 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat39 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat39 * u_xlat39;
    u_xlat39 = u_xlat39 * u_xlat4.x;
    u_xlat39 = u_xlat39 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_37 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_37 = min(u_xlat16_37, 1.0);
        u_xlat16_37 = (-u_xlat16_37) + 1.0;
        u_xlat16_26 = sqrt(u_xlat16_37);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat16 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat16;
        u_xlat16 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat40 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat5.xyz = vec3(u_xlat40) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat32.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat32.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat32.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat40 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat41 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat40 = max(u_xlat40, u_xlat41);
        u_xlat40 = max(u_xlat40, 9.99999996e-13);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat40) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_26) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat16) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat16 = u_xlat16 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat16) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat16 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat5.xy = vec2(u_xlat16) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat16) + u_xlat3.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = vec3(u_xlat16) * u_xlat6.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat41 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat41 = inversesqrt(u_xlat41);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat41) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat15.x = log2(u_xlat16);
        u_xlat15.xy = u_xlat15.xx * vec2(260.0, 40.0);
        u_xlat15.xy = exp2(u_xlat15.xy);
        u_xlat15.xy = u_xlat15.xy * vec2(0.899999976, 0.0900000036);
        u_xlat15.x = u_xlat15.y + u_xlat15.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat15.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat15.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat15.x = max(u_xlat15.x, 0.0299999993);
        u_xlat15.x = min(u_xlat15.x, 0.800000012);
        u_xlat3.x = u_xlat15.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat4.x = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat4.x = u_xlat4.x * u_xlat16 + _LightShadowData.x;
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz * u_xlat4.xxx + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = u_xlat4.xxx * _LightColor0.xyz;
    u_xlat16_11.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = u_xlat16_10.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_11.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat39) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat39 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat39);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb39 = _Fade<0.999000013;
    if(u_xlatb39){
        u_xlat28.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat28.xyxx, (-u_xlat28.xyxx)).xy;
        u_xlat28.xy = fract(u_xlat28.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat28;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat28.x : (-u_xlat28.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat28.y : (-u_xlat28.y);
            u_xlat28 = hlslcc_movcTemp;
        }
        u_xlat28.xy = u_xlat28.xy * vec2(4.0, 4.0);
        u_xlati28.xy = ivec2(u_xlat28.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati28.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati28.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati28.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = (-u_xlat39) * 0.0625 + _Fade;
        u_xlatb39 = u_xlat39<0.0;
        if(u_xlatb39){discard;}
    }
    u_xlatb39 = 1.0<_RetroColorLevels;
    if(u_xlatb39){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb28.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb28.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb28.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = u_xlat39 * 0.0625 + -0.5;
        u_xlat39 = u_xlat39 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat39);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "VERTEXLIGHT_ON" }
"// 12890 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
vec3 u_xlat4;
vec4 u_xlat5;
mediump vec3 u_xlat16_5;
vec4 u_xlat6;
mediump vec4 u_xlat16_6;
vec4 u_xlat7;
mediump vec3 u_xlat16_7;
vec4 u_xlat8;
float u_xlat9;
float u_xlat27;
int u_xlati27;
uint u_xlatu27;
bool u_xlatb27;
float u_xlat28;
mediump float u_xlat16_32;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat9 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat9;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlatb27 = 0.0<_RetroSnap;
    if(u_xlatb27){
        u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 1)].xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati27].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 2)].xyz * u_xlat1.zzz + u_xlat2.xyz;
        u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 3)].xyz;
        u_xlat28 = max(abs(u_xlat2.z), 0.25);
        u_xlat28 = u_xlat28 * _RetroSnap;
        u_xlat2.xy = u_xlat2.xy / vec2(u_xlat28);
        u_xlat2.xy = roundEven(u_xlat2.xy);
        u_xlat2.xy = vec2(u_xlat28) * u_xlat2.xy;
        u_xlat3.xyz = u_xlat2.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 1)].xyz;
        u_xlat2.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati27].xyz * u_xlat2.xxx + u_xlat3.xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 2)].xyz * u_xlat2.zzz + u_xlat2.xyw;
        u_xlat1.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 3)].xyz;
    }
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat1.zzzz + u_xlat2;
    u_xlat2 = u_xlat2 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)];
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat27 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat3.xyz = vec3(u_xlat27) * u_xlat3.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    vs_TEXCOORD6.xyz = (-u_xlat1.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat27 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat4.xyz = vec3(u_xlat27) * _LightColor0.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_5.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_5.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_5.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_6 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_7.x = dot(unity_SHBr, u_xlat16_6);
    u_xlat16_7.y = dot(unity_SHBg, u_xlat16_6);
    u_xlat16_7.z = dot(unity_SHBb, u_xlat16_6);
    u_xlat16_32 = u_xlat3.y * u_xlat3.y;
    u_xlat16_32 = u_xlat3.x * u_xlat3.x + (-u_xlat16_32);
    u_xlat16_6.xyz = unity_SHC.xyz * vec3(u_xlat16_32) + u_xlat16_7.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat6 = (-u_xlat1.xxxx) + unity_4LightPosX0;
    u_xlat7 = (-u_xlat1.yyyy) + unity_4LightPosY0;
    u_xlat1 = (-u_xlat1.zzzz) + unity_4LightPosZ0;
    u_xlat8 = u_xlat7 * u_xlat7;
    u_xlat8 = u_xlat6 * u_xlat6 + u_xlat8;
    u_xlat8 = u_xlat1 * u_xlat1 + u_xlat8;
    u_xlat8 = max(u_xlat8, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat7 = u_xlat3.yyyy * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat3.xxxx + u_xlat7;
    u_xlat1 = u_xlat1 * u_xlat3.zzzz + u_xlat6;
    u_xlat6 = inversesqrt(u_xlat8);
    u_xlat1 = u_xlat1 * u_xlat6;
    u_xlat1 = max(u_xlat1, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat8 * unity_4LightAtten0 + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat6 = vec4(1.0, 1.0, 1.0, 1.0) / u_xlat6;
    u_xlat1 = u_xlat1 * u_xlat6;
    u_xlat8.xyz = u_xlat1.yyy * unity_LightColor[1].xyz;
    u_xlat8.xyz = unity_LightColor[0].xyz * u_xlat1.xxx + u_xlat8.xyz;
    u_xlat1.xyz = unity_LightColor[2].xyz * u_xlat1.zzz + u_xlat8.xyz;
    u_xlat1.xyz = unity_LightColor[3].xyz * u_xlat1.www + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + u_xlat16_5.xyz;
    u_xlat8.xz = u_xlat2.xw * vec2(0.5, 0.5);
    u_xlat27 = u_xlat2.y * _ProjectionParams.x;
    u_xlat8.w = u_xlat27 * 0.5;
    vs_TEXCOORD3.xy = u_xlat8.zz + u_xlat8.xw;
    u_xlat5 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat5 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat5;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat5;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat5 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat5 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat5;
    u_xlat5 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat5;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat5;
    gl_Position = u_xlat2;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat4.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    vs_TEXCOORD3.zw = u_xlat2.zw;
    vs_TEXCOORD7.xyz = u_xlat3.xyz;
    vs_TEXCOORD8 = in_COLOR0.x;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
UNITY_LOCATION(3) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(4) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
mediump vec3 u_xlat16_11;
vec2 u_xlat15;
float u_xlat16;
mediump float u_xlat16_26;
vec2 u_xlat28;
ivec2 u_xlati28;
bvec2 u_xlatb28;
vec2 u_xlat32;
float u_xlat36;
mediump float u_xlat16_37;
float u_xlat39;
bool u_xlatb39;
float u_xlat40;
float u_xlat41;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat0.xyz = vec3(u_xlat36) * u_xlat0.xyz;
    u_xlat36 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat3.xyz = vec3(u_xlat36) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat36) + _WorldSpaceLightPos0.xyz;
    u_xlat36 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat4.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat36 = log2(u_xlat36);
    u_xlat36 = u_xlat36 * 10.0;
    u_xlat36 = exp2(u_xlat36);
    u_xlat36 = u_xlat36 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat39 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat39 * u_xlat39;
    u_xlat39 = u_xlat39 * u_xlat4.x;
    u_xlat39 = u_xlat39 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_37 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_37 = min(u_xlat16_37, 1.0);
        u_xlat16_37 = (-u_xlat16_37) + 1.0;
        u_xlat16_26 = sqrt(u_xlat16_37);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat16 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat16;
        u_xlat16 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat40 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat5.xyz = vec3(u_xlat40) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat32.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat32.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat32.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat40 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat41 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat40 = max(u_xlat40, u_xlat41);
        u_xlat40 = max(u_xlat40, 9.99999996e-13);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat40) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_26) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat16) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat16 = u_xlat16 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat16) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat16 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat5.xy = vec2(u_xlat16) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat16) + u_xlat3.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = vec3(u_xlat16) * u_xlat6.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat41 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat41 = inversesqrt(u_xlat41);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat41) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat15.x = log2(u_xlat16);
        u_xlat15.xy = u_xlat15.xx * vec2(260.0, 40.0);
        u_xlat15.xy = exp2(u_xlat15.xy);
        u_xlat15.xy = u_xlat15.xy * vec2(0.899999976, 0.0900000036);
        u_xlat15.x = u_xlat15.y + u_xlat15.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat15.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat15.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat15.x = max(u_xlat15.x, 0.0299999993);
        u_xlat15.x = min(u_xlat15.x, 0.800000012);
        u_xlat3.x = u_xlat15.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat4.x = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat4.x = u_xlat4.x * u_xlat16 + _LightShadowData.x;
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz * u_xlat4.xxx + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = u_xlat4.xxx * _LightColor0.xyz;
    u_xlat16_11.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = u_xlat16_10.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_11.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat39) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat39 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat39);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb39 = _Fade<0.999000013;
    if(u_xlatb39){
        u_xlat28.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat28.xyxx, (-u_xlat28.xyxx)).xy;
        u_xlat28.xy = fract(u_xlat28.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat28;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat28.x : (-u_xlat28.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat28.y : (-u_xlat28.y);
            u_xlat28 = hlslcc_movcTemp;
        }
        u_xlat28.xy = u_xlat28.xy * vec2(4.0, 4.0);
        u_xlati28.xy = ivec2(u_xlat28.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati28.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati28.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati28.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = (-u_xlat39) * 0.0625 + _Fade;
        u_xlatb39 = u_xlat39<0.0;
        if(u_xlatb39){discard;}
    }
    u_xlatb39 = 1.0<_RetroColorLevels;
    if(u_xlatb39){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb28.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb28.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb28.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = u_xlat39 * 0.0625 + -0.5;
        u_xlat39 = u_xlat39 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat39);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
"// 13209 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "VERTEXLIGHT_ON" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
vec4 u_xlat4;
mediump vec4 u_xlat16_4;
mediump vec3 u_xlat16_5;
vec4 u_xlat6;
mediump vec3 u_xlat16_6;
vec4 u_xlat7;
float u_xlat8;
float u_xlat24;
bool u_xlatb24;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat8 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat8;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat1.zzz + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat24 = max(abs(u_xlat2.z), 0.25);
    u_xlat24 = u_xlat24 * _RetroSnap;
    u_xlat2.xy = u_xlat2.xy / vec2(u_xlat24);
    u_xlat2.xy = roundEven(u_xlat2.xy);
    u_xlat2.xy = vec2(u_xlat24) * u_xlat2.xy;
    u_xlat3.xyz = u_xlat2.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat2.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat2.xxx + u_xlat3.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat2.zzz + u_xlat2.xyw;
    u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb24 = 0.0<_RetroSnap;
    u_xlat1.xyz = (bool(u_xlatb24)) ? u_xlat2.xyz : u_xlat1.xyz;
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat2;
    u_xlat2 = u_xlat2 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat2;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat24 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat3.xyz = vec3(u_xlat24) * u_xlat3.xyz;
    u_xlat24 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat4.xyz = vec3(u_xlat24) * _LightColor0.xyz;
    vs_TEXCOORD1.xyz = u_xlat4.xyz;
    u_xlat16_5.x = u_xlat3.y * u_xlat3.y;
    u_xlat16_5.x = u_xlat3.x * u_xlat3.x + (-u_xlat16_5.x);
    u_xlat16_4 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_4);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_4);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_4);
    u_xlat16_5.xyz = unity_SHC.xyz * u_xlat16_5.xxx + u_xlat16_6.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_6.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_6.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_6.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat4 = (-u_xlat1.xxxx) + unity_4LightPosX0;
    u_xlat6 = (-u_xlat1.yyyy) + unity_4LightPosY0;
    u_xlat7 = u_xlat3.yyyy * u_xlat6;
    u_xlat6 = u_xlat6 * u_xlat6;
    u_xlat6 = u_xlat4 * u_xlat4 + u_xlat6;
    u_xlat4 = u_xlat4 * u_xlat3.xxxx + u_xlat7;
    u_xlat7 = (-u_xlat1.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD6.xyz = (-u_xlat1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat1 = u_xlat7 * u_xlat3.zzzz + u_xlat4;
    u_xlat4 = u_xlat7 * u_xlat7 + u_xlat6;
    u_xlat4 = max(u_xlat4, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    vs_TEXCOORD7.xyz = u_xlat3.xyz;
    u_xlat3 = inversesqrt(u_xlat4);
    u_xlat4 = u_xlat4 * unity_4LightAtten0 + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat4 = vec4(1.0, 1.0, 1.0, 1.0) / u_xlat4;
    u_xlat1 = u_xlat1 * u_xlat3;
    u_xlat1 = max(u_xlat1, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat1 = u_xlat4 * u_xlat1;
    u_xlat3.xyz = u_xlat1.yyy * unity_LightColor[1].xyz;
    u_xlat3.xyz = unity_LightColor[0].xyz * u_xlat1.xxx + u_xlat3.xyz;
    u_xlat1.xyz = unity_LightColor[2].xyz * u_xlat1.zzz + u_xlat3.xyz;
    u_xlat1.xyz = unity_LightColor[3].xyz * u_xlat1.www + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + u_xlat16_5.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat24 = u_xlat2.y * _ProjectionParams.x;
    u_xlat1.w = u_xlat24 * 0.5;
    u_xlat1.xz = u_xlat2.xw * vec2(0.5, 0.5);
    vs_TEXCOORD3.zw = u_xlat2.zw;
    vs_TEXCOORD3.xy = u_xlat1.zz + u_xlat1.xw;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD8 = in_COLOR0.x;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
UNITY_LOCATION(3) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(4) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
mediump vec3 u_xlat16_11;
vec2 u_xlat15;
float u_xlat16;
mediump float u_xlat16_26;
vec2 u_xlat28;
ivec2 u_xlati28;
bvec2 u_xlatb28;
vec2 u_xlat32;
float u_xlat36;
mediump float u_xlat16_37;
float u_xlat39;
bool u_xlatb39;
float u_xlat40;
float u_xlat41;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat0.xyz = vec3(u_xlat36) * u_xlat0.xyz;
    u_xlat36 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat3.xyz = vec3(u_xlat36) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat36) + _WorldSpaceLightPos0.xyz;
    u_xlat36 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat4.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat36 = log2(u_xlat36);
    u_xlat36 = u_xlat36 * 10.0;
    u_xlat36 = exp2(u_xlat36);
    u_xlat36 = u_xlat36 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat39 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat39 * u_xlat39;
    u_xlat39 = u_xlat39 * u_xlat4.x;
    u_xlat39 = u_xlat39 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_37 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_37 = min(u_xlat16_37, 1.0);
        u_xlat16_37 = (-u_xlat16_37) + 1.0;
        u_xlat16_26 = sqrt(u_xlat16_37);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat16 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat16;
        u_xlat16 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat40 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat5.xyz = vec3(u_xlat40) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat32.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat32.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat32.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat40 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat41 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat40 = max(u_xlat40, u_xlat41);
        u_xlat40 = max(u_xlat40, 9.99999996e-13);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat40) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_26) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat16) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat16 = u_xlat16 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat16) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat16 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat5.xy = vec2(u_xlat16) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat16) + u_xlat3.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = vec3(u_xlat16) * u_xlat6.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat41 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat41 = inversesqrt(u_xlat41);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat41) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat15.x = log2(u_xlat16);
        u_xlat15.xy = u_xlat15.xx * vec2(260.0, 40.0);
        u_xlat15.xy = exp2(u_xlat15.xy);
        u_xlat15.xy = u_xlat15.xy * vec2(0.899999976, 0.0900000036);
        u_xlat15.x = u_xlat15.y + u_xlat15.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat15.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat15.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat15.x = max(u_xlat15.x, 0.0299999993);
        u_xlat15.x = min(u_xlat15.x, 0.800000012);
        u_xlat3.x = u_xlat15.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat4.x = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat4.x = u_xlat4.x * u_xlat16 + _LightShadowData.x;
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz * u_xlat4.xxx + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = u_xlat4.xxx * _LightColor0.xyz;
    u_xlat16_11.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = u_xlat16_10.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_11.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat39) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat39 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat39);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb39 = _Fade<0.999000013;
    if(u_xlatb39){
        u_xlat28.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat28.xyxx, (-u_xlat28.xyxx)).xy;
        u_xlat28.xy = fract(u_xlat28.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat28;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat28.x : (-u_xlat28.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat28.y : (-u_xlat28.y);
            u_xlat28 = hlslcc_movcTemp;
        }
        u_xlat28.xy = u_xlat28.xy * vec2(4.0, 4.0);
        u_xlati28.xy = ivec2(u_xlat28.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati28.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati28.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati28.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = (-u_xlat39) * 0.0625 + _Fade;
        u_xlatb39 = u_xlat39<0.0;
        if(u_xlatb39){discard;}
    }
    u_xlatb39 = 1.0<_RetroColorLevels;
    if(u_xlatb39){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb28.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb28.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb28.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = u_xlat39 * 0.0625 + -0.5;
        u_xlat39 = u_xlat39 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat39);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "VERTEXLIGHT_ON" }
"// 12890 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
vec3 u_xlat4;
vec4 u_xlat5;
mediump vec3 u_xlat16_5;
vec4 u_xlat6;
mediump vec4 u_xlat16_6;
vec4 u_xlat7;
mediump vec3 u_xlat16_7;
vec4 u_xlat8;
float u_xlat9;
float u_xlat27;
int u_xlati27;
uint u_xlatu27;
bool u_xlatb27;
float u_xlat28;
mediump float u_xlat16_32;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat9 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat9;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlatb27 = 0.0<_RetroSnap;
    if(u_xlatb27){
        u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 1)].xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati27].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 2)].xyz * u_xlat1.zzz + u_xlat2.xyz;
        u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 3)].xyz;
        u_xlat28 = max(abs(u_xlat2.z), 0.25);
        u_xlat28 = u_xlat28 * _RetroSnap;
        u_xlat2.xy = u_xlat2.xy / vec2(u_xlat28);
        u_xlat2.xy = roundEven(u_xlat2.xy);
        u_xlat2.xy = vec2(u_xlat28) * u_xlat2.xy;
        u_xlat3.xyz = u_xlat2.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 1)].xyz;
        u_xlat2.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati27].xyz * u_xlat2.xxx + u_xlat3.xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 2)].xyz * u_xlat2.zzz + u_xlat2.xyw;
        u_xlat1.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 3)].xyz;
    }
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat1.zzzz + u_xlat2;
    u_xlat2 = u_xlat2 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)];
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat27 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat3.xyz = vec3(u_xlat27) * u_xlat3.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    vs_TEXCOORD6.xyz = (-u_xlat1.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat27 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat4.xyz = vec3(u_xlat27) * _LightColor0.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_5.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_5.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_5.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_6 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_7.x = dot(unity_SHBr, u_xlat16_6);
    u_xlat16_7.y = dot(unity_SHBg, u_xlat16_6);
    u_xlat16_7.z = dot(unity_SHBb, u_xlat16_6);
    u_xlat16_32 = u_xlat3.y * u_xlat3.y;
    u_xlat16_32 = u_xlat3.x * u_xlat3.x + (-u_xlat16_32);
    u_xlat16_6.xyz = unity_SHC.xyz * vec3(u_xlat16_32) + u_xlat16_7.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat6 = (-u_xlat1.xxxx) + unity_4LightPosX0;
    u_xlat7 = (-u_xlat1.yyyy) + unity_4LightPosY0;
    u_xlat1 = (-u_xlat1.zzzz) + unity_4LightPosZ0;
    u_xlat8 = u_xlat7 * u_xlat7;
    u_xlat8 = u_xlat6 * u_xlat6 + u_xlat8;
    u_xlat8 = u_xlat1 * u_xlat1 + u_xlat8;
    u_xlat8 = max(u_xlat8, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat7 = u_xlat3.yyyy * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat3.xxxx + u_xlat7;
    u_xlat1 = u_xlat1 * u_xlat3.zzzz + u_xlat6;
    u_xlat6 = inversesqrt(u_xlat8);
    u_xlat1 = u_xlat1 * u_xlat6;
    u_xlat1 = max(u_xlat1, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat8 * unity_4LightAtten0 + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat6 = vec4(1.0, 1.0, 1.0, 1.0) / u_xlat6;
    u_xlat1 = u_xlat1 * u_xlat6;
    u_xlat8.xyz = u_xlat1.yyy * unity_LightColor[1].xyz;
    u_xlat8.xyz = unity_LightColor[0].xyz * u_xlat1.xxx + u_xlat8.xyz;
    u_xlat1.xyz = unity_LightColor[2].xyz * u_xlat1.zzz + u_xlat8.xyz;
    u_xlat1.xyz = unity_LightColor[3].xyz * u_xlat1.www + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + u_xlat16_5.xyz;
    u_xlat8.xz = u_xlat2.xw * vec2(0.5, 0.5);
    u_xlat27 = u_xlat2.y * _ProjectionParams.x;
    u_xlat8.w = u_xlat27 * 0.5;
    vs_TEXCOORD3.xy = u_xlat8.zz + u_xlat8.xw;
    u_xlat5 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat5 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat5;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat5;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat5 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat5 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat5;
    u_xlat5 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat5;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat5;
    gl_Position = u_xlat2;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat4.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    vs_TEXCOORD3.zw = u_xlat2.zw;
    vs_TEXCOORD7.xyz = u_xlat3.xyz;
    vs_TEXCOORD8 = in_COLOR0.x;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
UNITY_LOCATION(3) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(4) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
mediump vec3 u_xlat16_11;
vec2 u_xlat15;
float u_xlat16;
mediump float u_xlat16_26;
vec2 u_xlat28;
ivec2 u_xlati28;
bvec2 u_xlatb28;
vec2 u_xlat32;
float u_xlat36;
mediump float u_xlat16_37;
float u_xlat39;
bool u_xlatb39;
float u_xlat40;
float u_xlat41;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat0.xyz = vec3(u_xlat36) * u_xlat0.xyz;
    u_xlat36 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat3.xyz = vec3(u_xlat36) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat36) + _WorldSpaceLightPos0.xyz;
    u_xlat36 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat4.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat36 = log2(u_xlat36);
    u_xlat36 = u_xlat36 * 10.0;
    u_xlat36 = exp2(u_xlat36);
    u_xlat36 = u_xlat36 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat39 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat39 * u_xlat39;
    u_xlat39 = u_xlat39 * u_xlat4.x;
    u_xlat39 = u_xlat39 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_37 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_37 = min(u_xlat16_37, 1.0);
        u_xlat16_37 = (-u_xlat16_37) + 1.0;
        u_xlat16_26 = sqrt(u_xlat16_37);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat16 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat16;
        u_xlat16 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat40 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat5.xyz = vec3(u_xlat40) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat32.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat32.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat32.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat40 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat41 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat40 = max(u_xlat40, u_xlat41);
        u_xlat40 = max(u_xlat40, 9.99999996e-13);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat40) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_26) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat16) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat16 = u_xlat16 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat16) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat16 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat5.xy = vec2(u_xlat16) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat16) + u_xlat3.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = vec3(u_xlat16) * u_xlat6.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat41 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat41 = inversesqrt(u_xlat41);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat41) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat15.x = log2(u_xlat16);
        u_xlat15.xy = u_xlat15.xx * vec2(260.0, 40.0);
        u_xlat15.xy = exp2(u_xlat15.xy);
        u_xlat15.xy = u_xlat15.xy * vec2(0.899999976, 0.0900000036);
        u_xlat15.x = u_xlat15.y + u_xlat15.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat15.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat15.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat15.x = max(u_xlat15.x, 0.0299999993);
        u_xlat15.x = min(u_xlat15.x, 0.800000012);
        u_xlat3.x = u_xlat15.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat4.x = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat4.x = u_xlat4.x * u_xlat16 + _LightShadowData.x;
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz * u_xlat4.xxx + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = u_xlat4.xxx * _LightColor0.xyz;
    u_xlat16_11.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = u_xlat16_10.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_11.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat39) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat39 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat39);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb39 = _Fade<0.999000013;
    if(u_xlatb39){
        u_xlat28.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat28.xyxx, (-u_xlat28.xyxx)).xy;
        u_xlat28.xy = fract(u_xlat28.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat28;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat28.x : (-u_xlat28.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat28.y : (-u_xlat28.y);
            u_xlat28 = hlslcc_movcTemp;
        }
        u_xlat28.xy = u_xlat28.xy * vec2(4.0, 4.0);
        u_xlati28.xy = ivec2(u_xlat28.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati28.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati28.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati28.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = (-u_xlat39) * 0.0625 + _Fade;
        u_xlatb39 = u_xlat39<0.0;
        if(u_xlatb39){discard;}
    }
    u_xlatb39 = 1.0<_RetroColorLevels;
    if(u_xlatb39){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb28.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb28.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb28.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = u_xlat39 * 0.0625 + -0.5;
        u_xlat39 = u_xlat39 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat39);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
"// 13209 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
mediump vec4 u_xlat16_2;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
float u_xlat5;
float u_xlat15;
bool u_xlatb15;
float u_xlat16;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat5 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat5;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyw = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat0.xyw;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat15 = max(abs(u_xlat1.z), 0.25);
    u_xlat15 = u_xlat15 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat15);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat15) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb15 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb15)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD6.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat0 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat0;
    u_xlat1.x = u_xlat0.z * unity_FogParams.x;
    u_xlat1.x = u_xlat1.x * (-u_xlat1.x);
    vs_TEXCOORD4 = exp2(u_xlat1.x);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat16 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat16 = inversesqrt(u_xlat16);
    u_xlat1.xyz = vec3(u_xlat16) * u_xlat1.xyz;
    u_xlat2.x = dot(u_xlat1.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
    u_xlat2.xyz = u_xlat2.xxx * _LightColor0.xyz;
    vs_TEXCOORD1.xyz = u_xlat2.xyz;
    u_xlat16_3.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_3.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_3.x);
    u_xlat16_2 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_2);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_2);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_2);
    u_xlat16_3.xyz = unity_SHC.xyz * u_xlat16_3.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_4.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_4.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_4.z = dot(unity_SHAb, u_xlat1);
    vs_TEXCOORD7.xyz = u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat16_3.xyz + u_xlat16_4.xyz;
    u_xlat0.y = u_xlat0.y * _ProjectionParams.x;
    u_xlat1.xzw = u_xlat0.xwy * vec3(0.5, 0.5, 0.5);
    vs_TEXCOORD3.zw = u_xlat0.zw;
    vs_TEXCOORD3.xy = u_xlat1.zz + u_xlat1.xw;
    vs_TEXCOORD8 = in_COLOR0.x;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD4;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
vec2 u_xlat14;
float u_xlat15;
mediump float u_xlat16_24;
vec2 u_xlat26;
ivec2 u_xlati26;
bvec2 u_xlatb26;
vec2 u_xlat30;
float u_xlat33;
mediump float u_xlat16_34;
float u_xlat36;
bool u_xlatb36;
float u_xlat37;
float u_xlat38;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat0.xyz = vec3(u_xlat33) * u_xlat0.xyz;
    u_xlat33 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat3.xyz = vec3(u_xlat33) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat33) + _WorldSpaceLightPos0.xyz;
    u_xlat33 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat4.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat33 = clamp(u_xlat33, 0.0, 1.0);
    u_xlat33 = log2(u_xlat33);
    u_xlat33 = u_xlat33 * 10.0;
    u_xlat33 = exp2(u_xlat33);
    u_xlat33 = u_xlat33 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat36 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat36 * u_xlat36;
    u_xlat36 = u_xlat36 * u_xlat4.x;
    u_xlat36 = u_xlat36 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_34 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_34 = min(u_xlat16_34, 1.0);
        u_xlat16_34 = (-u_xlat16_34) + 1.0;
        u_xlat16_24 = sqrt(u_xlat16_34);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat15 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat15;
        u_xlat15 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat37 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat5.xyz = vec3(u_xlat37) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat30.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat30.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat30.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat37 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat38 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat37 = max(u_xlat37, u_xlat38);
        u_xlat37 = max(u_xlat37, 9.99999996e-13);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat37) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_24) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat15) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat15 = u_xlat15 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat15) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat15 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat5.xy = vec2(u_xlat15) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat15) + u_xlat3.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = vec3(u_xlat15) * u_xlat6.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat38 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat38 = inversesqrt(u_xlat38);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat38) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat14.x = log2(u_xlat15);
        u_xlat14.xy = u_xlat14.xx * vec2(260.0, 40.0);
        u_xlat14.xy = exp2(u_xlat14.xy);
        u_xlat14.xy = u_xlat14.xy * vec2(0.899999976, 0.0900000036);
        u_xlat14.x = u_xlat14.y + u_xlat14.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat14.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat14.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat14.x = max(u_xlat14.x, 0.0299999993);
        u_xlat14.x = min(u_xlat14.x, 0.800000012);
        u_xlat3.x = u_xlat14.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = _LightColor0.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_10.xyz;
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat36 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat36);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb36 = _Fade<0.999000013;
    if(u_xlatb36){
        u_xlat26.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat26.xyxx, (-u_xlat26.xyxx)).xy;
        u_xlat26.xy = fract(u_xlat26.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat26;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat26.x : (-u_xlat26.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat26.y : (-u_xlat26.y);
            u_xlat26 = hlslcc_movcTemp;
        }
        u_xlat26.xy = u_xlat26.xy * vec2(4.0, 4.0);
        u_xlati26.xy = ivec2(u_xlat26.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati26.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati26.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati26.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = (-u_xlat36) * 0.0625 + _Fade;
        u_xlatb36 = u_xlat36<0.0;
        if(u_xlatb36){discard;}
    }
    u_xlatb36 = 1.0<_RetroColorLevels;
    if(u_xlatb36){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb26.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb26.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb26.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = u_xlat36 * 0.0625 + -0.5;
        u_xlat36 = u_xlat36 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat36);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat36 = vs_TEXCOORD4;
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat3.xyz = u_xlat3.xyz + (-unity_FogColor.xyz);
    u_xlat3.xyz = vec3(u_xlat36) * u_xlat3.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" }
"// 11767 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec3 u_xlat16_3;
mediump vec4 u_xlat16_4;
mediump vec3 u_xlat16_5;
vec4 u_xlat6;
float u_xlat7;
float u_xlat21;
int u_xlati21;
uint u_xlatu21;
bool u_xlatb21;
float u_xlat22;
mediump float u_xlat16_24;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat7 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat7;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyw = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat0.xyw;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    if(u_xlatb21){
        u_xlati21 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati21 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati21].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati21 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati21 + 3)].xyz;
        u_xlat22 = max(abs(u_xlat1.z), 0.25);
        u_xlat22 = u_xlat22 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat22);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat22) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati21 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati21].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati21 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati21 + 3)].xyz;
    }
    u_xlati21 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati21 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati21] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati21 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati21 + 3)];
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat21 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat21 = inversesqrt(u_xlat21);
    u_xlat2.xyz = vec3(u_xlat21) * u_xlat2.xyz;
    u_xlatu21 = gl_ViewID_OVR;
    vs_TEXCOORD6.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu21)].xyz;
    u_xlat0.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.xyz = u_xlat0.xxx * _LightColor0.xyz;
    u_xlat2.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat2);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat2);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat2);
    u_xlat16_4 = u_xlat2.yzzx * u_xlat2.xyzz;
    u_xlat16_5.x = dot(unity_SHBr, u_xlat16_4);
    u_xlat16_5.y = dot(unity_SHBg, u_xlat16_4);
    u_xlat16_5.z = dot(unity_SHBb, u_xlat16_4);
    u_xlat16_24 = u_xlat2.y * u_xlat2.y;
    u_xlat16_24 = u_xlat2.x * u_xlat2.x + (-u_xlat16_24);
    u_xlat16_4.xyz = unity_SHC.xyz * vec3(u_xlat16_24) + u_xlat16_5.xyz;
    vs_TEXCOORD2.xyz = u_xlat16_3.xyz + u_xlat16_4.xyz;
    u_xlat6.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat21 = u_xlat1.y * _ProjectionParams.x;
    u_xlat6.w = u_xlat21 * 0.5;
    vs_TEXCOORD3.xy = u_xlat6.zz + u_xlat6.xw;
    u_xlat21 = u_xlat1.z * unity_FogParams.x;
    u_xlat21 = u_xlat21 * (-u_xlat21);
    vs_TEXCOORD4 = exp2(u_xlat21);
    gl_Position = u_xlat1;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    vs_TEXCOORD3.zw = u_xlat1.zw;
    vs_TEXCOORD7.xyz = u_xlat2.xyz;
    vs_TEXCOORD8 = in_COLOR0.x;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD4;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
vec2 u_xlat14;
float u_xlat15;
mediump float u_xlat16_24;
vec2 u_xlat26;
ivec2 u_xlati26;
bvec2 u_xlatb26;
vec2 u_xlat30;
float u_xlat33;
mediump float u_xlat16_34;
float u_xlat36;
bool u_xlatb36;
float u_xlat37;
float u_xlat38;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat0.xyz = vec3(u_xlat33) * u_xlat0.xyz;
    u_xlat33 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat3.xyz = vec3(u_xlat33) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat33) + _WorldSpaceLightPos0.xyz;
    u_xlat33 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat4.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat33 = clamp(u_xlat33, 0.0, 1.0);
    u_xlat33 = log2(u_xlat33);
    u_xlat33 = u_xlat33 * 10.0;
    u_xlat33 = exp2(u_xlat33);
    u_xlat33 = u_xlat33 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat36 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat36 * u_xlat36;
    u_xlat36 = u_xlat36 * u_xlat4.x;
    u_xlat36 = u_xlat36 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_34 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_34 = min(u_xlat16_34, 1.0);
        u_xlat16_34 = (-u_xlat16_34) + 1.0;
        u_xlat16_24 = sqrt(u_xlat16_34);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat15 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat15;
        u_xlat15 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat37 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat5.xyz = vec3(u_xlat37) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat30.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat30.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat30.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat37 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat38 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat37 = max(u_xlat37, u_xlat38);
        u_xlat37 = max(u_xlat37, 9.99999996e-13);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat37) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_24) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat15) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat15 = u_xlat15 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat15) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat15 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat5.xy = vec2(u_xlat15) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat15) + u_xlat3.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = vec3(u_xlat15) * u_xlat6.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat38 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat38 = inversesqrt(u_xlat38);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat38) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat14.x = log2(u_xlat15);
        u_xlat14.xy = u_xlat14.xx * vec2(260.0, 40.0);
        u_xlat14.xy = exp2(u_xlat14.xy);
        u_xlat14.xy = u_xlat14.xy * vec2(0.899999976, 0.0900000036);
        u_xlat14.x = u_xlat14.y + u_xlat14.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat14.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat14.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat14.x = max(u_xlat14.x, 0.0299999993);
        u_xlat14.x = min(u_xlat14.x, 0.800000012);
        u_xlat3.x = u_xlat14.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = _LightColor0.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_10.xyz;
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat36 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat36);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb36 = _Fade<0.999000013;
    if(u_xlatb36){
        u_xlat26.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat26.xyxx, (-u_xlat26.xyxx)).xy;
        u_xlat26.xy = fract(u_xlat26.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat26;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat26.x : (-u_xlat26.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat26.y : (-u_xlat26.y);
            u_xlat26 = hlslcc_movcTemp;
        }
        u_xlat26.xy = u_xlat26.xy * vec2(4.0, 4.0);
        u_xlati26.xy = ivec2(u_xlat26.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati26.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati26.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati26.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = (-u_xlat36) * 0.0625 + _Fade;
        u_xlatb36 = u_xlat36<0.0;
        if(u_xlatb36){discard;}
    }
    u_xlatb36 = 1.0<_RetroColorLevels;
    if(u_xlatb36){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb26.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb26.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb26.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = u_xlat36 * 0.0625 + -0.5;
        u_xlat36 = u_xlat36 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat36);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat36 = vs_TEXCOORD4;
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat3.xyz = u_xlat3.xyz + (-unity_FogColor.xyz);
    u_xlat3.xyz = vec3(u_xlat36) * u_xlat3.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "STEREO_MULTIVIEW_ON" }
"// 12099 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
mediump vec4 u_xlat16_2;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
float u_xlat5;
float u_xlat15;
bool u_xlatb15;
float u_xlat16;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat5 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat5;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyw = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat0.xyw;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat15 = max(abs(u_xlat1.z), 0.25);
    u_xlat15 = u_xlat15 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat15);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat15) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb15 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb15)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD6.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat0 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat0;
    u_xlat1.x = u_xlat0.z * unity_FogParams.x;
    u_xlat1.x = u_xlat1.x * (-u_xlat1.x);
    vs_TEXCOORD4 = exp2(u_xlat1.x);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat16 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat16 = inversesqrt(u_xlat16);
    u_xlat1.xyz = vec3(u_xlat16) * u_xlat1.xyz;
    u_xlat2.x = dot(u_xlat1.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
    u_xlat2.xyz = u_xlat2.xxx * _LightColor0.xyz;
    vs_TEXCOORD1.xyz = u_xlat2.xyz;
    u_xlat16_3.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_3.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_3.x);
    u_xlat16_2 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_2);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_2);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_2);
    u_xlat16_3.xyz = unity_SHC.xyz * u_xlat16_3.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_4.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_4.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_4.z = dot(unity_SHAb, u_xlat1);
    vs_TEXCOORD7.xyz = u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat16_3.xyz + u_xlat16_4.xyz;
    u_xlat0.y = u_xlat0.y * _ProjectionParams.x;
    u_xlat1.xzw = u_xlat0.xwy * vec3(0.5, 0.5, 0.5);
    vs_TEXCOORD3.zw = u_xlat0.zw;
    vs_TEXCOORD3.xy = u_xlat1.zz + u_xlat1.xw;
    vs_TEXCOORD8 = in_COLOR0.x;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD4;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
vec2 u_xlat14;
float u_xlat15;
mediump float u_xlat16_24;
vec2 u_xlat26;
ivec2 u_xlati26;
bvec2 u_xlatb26;
vec2 u_xlat30;
float u_xlat33;
mediump float u_xlat16_34;
float u_xlat36;
bool u_xlatb36;
float u_xlat37;
float u_xlat38;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat0.xyz = vec3(u_xlat33) * u_xlat0.xyz;
    u_xlat33 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat3.xyz = vec3(u_xlat33) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat33) + _WorldSpaceLightPos0.xyz;
    u_xlat33 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat4.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat33 = clamp(u_xlat33, 0.0, 1.0);
    u_xlat33 = log2(u_xlat33);
    u_xlat33 = u_xlat33 * 10.0;
    u_xlat33 = exp2(u_xlat33);
    u_xlat33 = u_xlat33 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat36 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat36 * u_xlat36;
    u_xlat36 = u_xlat36 * u_xlat4.x;
    u_xlat36 = u_xlat36 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_34 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_34 = min(u_xlat16_34, 1.0);
        u_xlat16_34 = (-u_xlat16_34) + 1.0;
        u_xlat16_24 = sqrt(u_xlat16_34);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat15 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat15;
        u_xlat15 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat37 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat5.xyz = vec3(u_xlat37) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat30.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat30.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat30.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat37 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat38 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat37 = max(u_xlat37, u_xlat38);
        u_xlat37 = max(u_xlat37, 9.99999996e-13);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat37) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_24) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat15) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat15 = u_xlat15 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat15) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat15 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat5.xy = vec2(u_xlat15) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat15) + u_xlat3.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = vec3(u_xlat15) * u_xlat6.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat38 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat38 = inversesqrt(u_xlat38);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat38) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat14.x = log2(u_xlat15);
        u_xlat14.xy = u_xlat14.xx * vec2(260.0, 40.0);
        u_xlat14.xy = exp2(u_xlat14.xy);
        u_xlat14.xy = u_xlat14.xy * vec2(0.899999976, 0.0900000036);
        u_xlat14.x = u_xlat14.y + u_xlat14.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat14.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat14.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat14.x = max(u_xlat14.x, 0.0299999993);
        u_xlat14.x = min(u_xlat14.x, 0.800000012);
        u_xlat3.x = u_xlat14.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = _LightColor0.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_10.xyz;
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat36 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat36);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb36 = _Fade<0.999000013;
    if(u_xlatb36){
        u_xlat26.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat26.xyxx, (-u_xlat26.xyxx)).xy;
        u_xlat26.xy = fract(u_xlat26.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat26;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat26.x : (-u_xlat26.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat26.y : (-u_xlat26.y);
            u_xlat26 = hlslcc_movcTemp;
        }
        u_xlat26.xy = u_xlat26.xy * vec2(4.0, 4.0);
        u_xlati26.xy = ivec2(u_xlat26.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati26.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati26.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati26.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = (-u_xlat36) * 0.0625 + _Fade;
        u_xlatb36 = u_xlat36<0.0;
        if(u_xlatb36){discard;}
    }
    u_xlatb36 = 1.0<_RetroColorLevels;
    if(u_xlatb36){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb26.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb26.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb26.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = u_xlat36 * 0.0625 + -0.5;
        u_xlat36 = u_xlat36 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat36);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat36 = vs_TEXCOORD4;
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat3.xyz = u_xlat3.xyz + (-unity_FogColor.xyz);
    u_xlat3.xyz = vec3(u_xlat36) * u_xlat3.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" }
"// 11767 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec3 u_xlat16_3;
mediump vec4 u_xlat16_4;
mediump vec3 u_xlat16_5;
vec4 u_xlat6;
float u_xlat7;
float u_xlat21;
int u_xlati21;
uint u_xlatu21;
bool u_xlatb21;
float u_xlat22;
mediump float u_xlat16_24;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat7 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat7;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyw = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat0.xyw;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    if(u_xlatb21){
        u_xlati21 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati21 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati21].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati21 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati21 + 3)].xyz;
        u_xlat22 = max(abs(u_xlat1.z), 0.25);
        u_xlat22 = u_xlat22 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat22);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat22) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati21 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati21].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati21 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati21 + 3)].xyz;
    }
    u_xlati21 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati21 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati21] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati21 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati21 + 3)];
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat21 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat21 = inversesqrt(u_xlat21);
    u_xlat2.xyz = vec3(u_xlat21) * u_xlat2.xyz;
    u_xlatu21 = gl_ViewID_OVR;
    vs_TEXCOORD6.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu21)].xyz;
    u_xlat0.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.xyz = u_xlat0.xxx * _LightColor0.xyz;
    u_xlat2.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat2);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat2);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat2);
    u_xlat16_4 = u_xlat2.yzzx * u_xlat2.xyzz;
    u_xlat16_5.x = dot(unity_SHBr, u_xlat16_4);
    u_xlat16_5.y = dot(unity_SHBg, u_xlat16_4);
    u_xlat16_5.z = dot(unity_SHBb, u_xlat16_4);
    u_xlat16_24 = u_xlat2.y * u_xlat2.y;
    u_xlat16_24 = u_xlat2.x * u_xlat2.x + (-u_xlat16_24);
    u_xlat16_4.xyz = unity_SHC.xyz * vec3(u_xlat16_24) + u_xlat16_5.xyz;
    vs_TEXCOORD2.xyz = u_xlat16_3.xyz + u_xlat16_4.xyz;
    u_xlat6.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat21 = u_xlat1.y * _ProjectionParams.x;
    u_xlat6.w = u_xlat21 * 0.5;
    vs_TEXCOORD3.xy = u_xlat6.zz + u_xlat6.xw;
    u_xlat21 = u_xlat1.z * unity_FogParams.x;
    u_xlat21 = u_xlat21 * (-u_xlat21);
    vs_TEXCOORD4 = exp2(u_xlat21);
    gl_Position = u_xlat1;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    vs_TEXCOORD3.zw = u_xlat1.zw;
    vs_TEXCOORD7.xyz = u_xlat2.xyz;
    vs_TEXCOORD8 = in_COLOR0.x;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD4;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
vec2 u_xlat14;
float u_xlat15;
mediump float u_xlat16_24;
vec2 u_xlat26;
ivec2 u_xlati26;
bvec2 u_xlatb26;
vec2 u_xlat30;
float u_xlat33;
mediump float u_xlat16_34;
float u_xlat36;
bool u_xlatb36;
float u_xlat37;
float u_xlat38;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat0.xyz = vec3(u_xlat33) * u_xlat0.xyz;
    u_xlat33 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat3.xyz = vec3(u_xlat33) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat33) + _WorldSpaceLightPos0.xyz;
    u_xlat33 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat4.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat33 = clamp(u_xlat33, 0.0, 1.0);
    u_xlat33 = log2(u_xlat33);
    u_xlat33 = u_xlat33 * 10.0;
    u_xlat33 = exp2(u_xlat33);
    u_xlat33 = u_xlat33 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat36 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat36 * u_xlat36;
    u_xlat36 = u_xlat36 * u_xlat4.x;
    u_xlat36 = u_xlat36 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_34 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_34 = min(u_xlat16_34, 1.0);
        u_xlat16_34 = (-u_xlat16_34) + 1.0;
        u_xlat16_24 = sqrt(u_xlat16_34);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat15 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat15;
        u_xlat15 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat37 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat5.xyz = vec3(u_xlat37) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat30.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat30.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat30.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat37 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat38 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat37 = max(u_xlat37, u_xlat38);
        u_xlat37 = max(u_xlat37, 9.99999996e-13);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat37) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_24) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat15) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat15 = u_xlat15 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat15) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat15 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat5.xy = vec2(u_xlat15) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat15) + u_xlat3.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = vec3(u_xlat15) * u_xlat6.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat38 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat38 = inversesqrt(u_xlat38);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat38) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat14.x = log2(u_xlat15);
        u_xlat14.xy = u_xlat14.xx * vec2(260.0, 40.0);
        u_xlat14.xy = exp2(u_xlat14.xy);
        u_xlat14.xy = u_xlat14.xy * vec2(0.899999976, 0.0900000036);
        u_xlat14.x = u_xlat14.y + u_xlat14.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat14.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat14.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat14.x = max(u_xlat14.x, 0.0299999993);
        u_xlat14.x = min(u_xlat14.x, 0.800000012);
        u_xlat3.x = u_xlat14.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = _LightColor0.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_10.xyz;
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat36 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat36);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb36 = _Fade<0.999000013;
    if(u_xlatb36){
        u_xlat26.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat26.xyxx, (-u_xlat26.xyxx)).xy;
        u_xlat26.xy = fract(u_xlat26.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat26;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat26.x : (-u_xlat26.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat26.y : (-u_xlat26.y);
            u_xlat26 = hlslcc_movcTemp;
        }
        u_xlat26.xy = u_xlat26.xy * vec2(4.0, 4.0);
        u_xlati26.xy = ivec2(u_xlat26.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati26.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati26.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati26.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = (-u_xlat36) * 0.0625 + _Fade;
        u_xlatb36 = u_xlat36<0.0;
        if(u_xlatb36){discard;}
    }
    u_xlatb36 = 1.0<_RetroColorLevels;
    if(u_xlatb36){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb26.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb26.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb26.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = u_xlat36 * 0.0625 + -0.5;
        u_xlat36 = u_xlat36 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat36);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat36 = vs_TEXCOORD4;
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat3.xyz = u_xlat3.xyz + (-unity_FogColor.xyz);
    u_xlat3.xyz = vec3(u_xlat36) * u_xlat3.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" }
"// 12099 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
mediump vec4 u_xlat16_2;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
float u_xlat5;
float u_xlat15;
bool u_xlatb15;
float u_xlat16;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat5 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat5;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyw = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat0.xyw;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat15 = max(abs(u_xlat1.z), 0.25);
    u_xlat15 = u_xlat15 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat15);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat15) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb15 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb15)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD6.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat0 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat0;
    u_xlat1.x = u_xlat0.z * unity_FogParams.x;
    u_xlat1.x = u_xlat1.x * (-u_xlat1.x);
    vs_TEXCOORD4 = exp2(u_xlat1.x);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat16 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat16 = inversesqrt(u_xlat16);
    u_xlat1.xyz = vec3(u_xlat16) * u_xlat1.xyz;
    u_xlat2.x = dot(u_xlat1.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
    u_xlat2.xyz = u_xlat2.xxx * _LightColor0.xyz;
    vs_TEXCOORD1.xyz = u_xlat2.xyz;
    u_xlat16_3.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_3.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_3.x);
    u_xlat16_2 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_2);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_2);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_2);
    u_xlat16_3.xyz = unity_SHC.xyz * u_xlat16_3.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_4.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_4.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_4.z = dot(unity_SHAb, u_xlat1);
    vs_TEXCOORD7.xyz = u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat16_3.xyz + u_xlat16_4.xyz;
    u_xlat0.y = u_xlat0.y * _ProjectionParams.x;
    u_xlat1.xzw = u_xlat0.xwy * vec3(0.5, 0.5, 0.5);
    vs_TEXCOORD3.zw = u_xlat0.zw;
    vs_TEXCOORD3.xy = u_xlat1.zz + u_xlat1.xw;
    vs_TEXCOORD8 = in_COLOR0.x;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD4;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
vec2 u_xlat14;
float u_xlat15;
mediump float u_xlat16_24;
vec2 u_xlat26;
ivec2 u_xlati26;
bvec2 u_xlatb26;
vec2 u_xlat30;
float u_xlat33;
mediump float u_xlat16_34;
float u_xlat36;
bool u_xlatb36;
float u_xlat37;
float u_xlat38;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat0.xyz = vec3(u_xlat33) * u_xlat0.xyz;
    u_xlat33 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat3.xyz = vec3(u_xlat33) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat33) + _WorldSpaceLightPos0.xyz;
    u_xlat33 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat4.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat33 = clamp(u_xlat33, 0.0, 1.0);
    u_xlat33 = log2(u_xlat33);
    u_xlat33 = u_xlat33 * 10.0;
    u_xlat33 = exp2(u_xlat33);
    u_xlat33 = u_xlat33 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat36 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat36 * u_xlat36;
    u_xlat36 = u_xlat36 * u_xlat4.x;
    u_xlat36 = u_xlat36 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_34 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_34 = min(u_xlat16_34, 1.0);
        u_xlat16_34 = (-u_xlat16_34) + 1.0;
        u_xlat16_24 = sqrt(u_xlat16_34);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat15 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat15;
        u_xlat15 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat37 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat5.xyz = vec3(u_xlat37) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat30.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat30.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat30.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat37 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat38 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat37 = max(u_xlat37, u_xlat38);
        u_xlat37 = max(u_xlat37, 9.99999996e-13);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat37) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_24) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat15) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat15 = u_xlat15 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat15) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat15 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat5.xy = vec2(u_xlat15) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat15) + u_xlat3.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = vec3(u_xlat15) * u_xlat6.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat38 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat38 = inversesqrt(u_xlat38);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat38) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat14.x = log2(u_xlat15);
        u_xlat14.xy = u_xlat14.xx * vec2(260.0, 40.0);
        u_xlat14.xy = exp2(u_xlat14.xy);
        u_xlat14.xy = u_xlat14.xy * vec2(0.899999976, 0.0900000036);
        u_xlat14.x = u_xlat14.y + u_xlat14.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat14.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat14.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat14.x = max(u_xlat14.x, 0.0299999993);
        u_xlat14.x = min(u_xlat14.x, 0.800000012);
        u_xlat3.x = u_xlat14.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = _LightColor0.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_10.xyz;
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat36 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat36);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb36 = _Fade<0.999000013;
    if(u_xlatb36){
        u_xlat26.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat26.xyxx, (-u_xlat26.xyxx)).xy;
        u_xlat26.xy = fract(u_xlat26.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat26;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat26.x : (-u_xlat26.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat26.y : (-u_xlat26.y);
            u_xlat26 = hlslcc_movcTemp;
        }
        u_xlat26.xy = u_xlat26.xy * vec2(4.0, 4.0);
        u_xlati26.xy = ivec2(u_xlat26.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati26.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati26.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati26.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = (-u_xlat36) * 0.0625 + _Fade;
        u_xlatb36 = u_xlat36<0.0;
        if(u_xlatb36){discard;}
    }
    u_xlatb36 = 1.0<_RetroColorLevels;
    if(u_xlatb36){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb26.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb26.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb26.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = u_xlat36 * 0.0625 + -0.5;
        u_xlat36 = u_xlat36 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat36);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat36 = vs_TEXCOORD4;
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat3.xyz = u_xlat3.xyz + (-unity_FogColor.xyz);
    u_xlat3.xyz = vec3(u_xlat36) * u_xlat3.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" }
"// 11767 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec3 u_xlat16_3;
mediump vec4 u_xlat16_4;
mediump vec3 u_xlat16_5;
vec4 u_xlat6;
float u_xlat7;
float u_xlat21;
int u_xlati21;
uint u_xlatu21;
bool u_xlatb21;
float u_xlat22;
mediump float u_xlat16_24;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat7 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat7;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyw = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat0.xyw;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    if(u_xlatb21){
        u_xlati21 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati21 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati21].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati21 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati21 + 3)].xyz;
        u_xlat22 = max(abs(u_xlat1.z), 0.25);
        u_xlat22 = u_xlat22 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat22);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat22) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati21 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati21].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati21 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati21 + 3)].xyz;
    }
    u_xlati21 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati21 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati21] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati21 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati21 + 3)];
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat21 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat21 = inversesqrt(u_xlat21);
    u_xlat2.xyz = vec3(u_xlat21) * u_xlat2.xyz;
    u_xlatu21 = gl_ViewID_OVR;
    vs_TEXCOORD6.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu21)].xyz;
    u_xlat0.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.xyz = u_xlat0.xxx * _LightColor0.xyz;
    u_xlat2.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat2);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat2);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat2);
    u_xlat16_4 = u_xlat2.yzzx * u_xlat2.xyzz;
    u_xlat16_5.x = dot(unity_SHBr, u_xlat16_4);
    u_xlat16_5.y = dot(unity_SHBg, u_xlat16_4);
    u_xlat16_5.z = dot(unity_SHBb, u_xlat16_4);
    u_xlat16_24 = u_xlat2.y * u_xlat2.y;
    u_xlat16_24 = u_xlat2.x * u_xlat2.x + (-u_xlat16_24);
    u_xlat16_4.xyz = unity_SHC.xyz * vec3(u_xlat16_24) + u_xlat16_5.xyz;
    vs_TEXCOORD2.xyz = u_xlat16_3.xyz + u_xlat16_4.xyz;
    u_xlat6.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat21 = u_xlat1.y * _ProjectionParams.x;
    u_xlat6.w = u_xlat21 * 0.5;
    vs_TEXCOORD3.xy = u_xlat6.zz + u_xlat6.xw;
    u_xlat21 = u_xlat1.z * unity_FogParams.x;
    u_xlat21 = u_xlat21 * (-u_xlat21);
    vs_TEXCOORD4 = exp2(u_xlat21);
    gl_Position = u_xlat1;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    vs_TEXCOORD3.zw = u_xlat1.zw;
    vs_TEXCOORD7.xyz = u_xlat2.xyz;
    vs_TEXCOORD8 = in_COLOR0.x;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD4;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
vec2 u_xlat14;
float u_xlat15;
mediump float u_xlat16_24;
vec2 u_xlat26;
ivec2 u_xlati26;
bvec2 u_xlatb26;
vec2 u_xlat30;
float u_xlat33;
mediump float u_xlat16_34;
float u_xlat36;
bool u_xlatb36;
float u_xlat37;
float u_xlat38;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat0.xyz = vec3(u_xlat33) * u_xlat0.xyz;
    u_xlat33 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat3.xyz = vec3(u_xlat33) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat33) + _WorldSpaceLightPos0.xyz;
    u_xlat33 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat4.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat33 = clamp(u_xlat33, 0.0, 1.0);
    u_xlat33 = log2(u_xlat33);
    u_xlat33 = u_xlat33 * 10.0;
    u_xlat33 = exp2(u_xlat33);
    u_xlat33 = u_xlat33 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat36 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat36 * u_xlat36;
    u_xlat36 = u_xlat36 * u_xlat4.x;
    u_xlat36 = u_xlat36 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_34 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_34 = min(u_xlat16_34, 1.0);
        u_xlat16_34 = (-u_xlat16_34) + 1.0;
        u_xlat16_24 = sqrt(u_xlat16_34);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat15 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat15;
        u_xlat15 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat37 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat5.xyz = vec3(u_xlat37) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat30.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat30.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat30.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat37 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat38 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat37 = max(u_xlat37, u_xlat38);
        u_xlat37 = max(u_xlat37, 9.99999996e-13);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat37) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_24) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat15) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat15 = u_xlat15 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat15) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat15 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat5.xy = vec2(u_xlat15) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat15) + u_xlat3.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = vec3(u_xlat15) * u_xlat6.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat38 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat38 = inversesqrt(u_xlat38);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat38) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat14.x = log2(u_xlat15);
        u_xlat14.xy = u_xlat14.xx * vec2(260.0, 40.0);
        u_xlat14.xy = exp2(u_xlat14.xy);
        u_xlat14.xy = u_xlat14.xy * vec2(0.899999976, 0.0900000036);
        u_xlat14.x = u_xlat14.y + u_xlat14.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat14.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat14.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat14.x = max(u_xlat14.x, 0.0299999993);
        u_xlat14.x = min(u_xlat14.x, 0.800000012);
        u_xlat3.x = u_xlat14.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = _LightColor0.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_10.xyz;
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat36 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat36);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb36 = _Fade<0.999000013;
    if(u_xlatb36){
        u_xlat26.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat26.xyxx, (-u_xlat26.xyxx)).xy;
        u_xlat26.xy = fract(u_xlat26.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat26;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat26.x : (-u_xlat26.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat26.y : (-u_xlat26.y);
            u_xlat26 = hlslcc_movcTemp;
        }
        u_xlat26.xy = u_xlat26.xy * vec2(4.0, 4.0);
        u_xlati26.xy = ivec2(u_xlat26.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati26.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati26.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati26.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = (-u_xlat36) * 0.0625 + _Fade;
        u_xlatb36 = u_xlat36<0.0;
        if(u_xlatb36){discard;}
    }
    u_xlatb36 = 1.0<_RetroColorLevels;
    if(u_xlatb36){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb26.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb26.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb26.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = u_xlat36 * 0.0625 + -0.5;
        u_xlat36 = u_xlat36 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat36);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat36 = vs_TEXCOORD4;
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat3.xyz = u_xlat3.xyz + (-unity_FogColor.xyz);
    u_xlat3.xyz = vec3(u_xlat36) * u_xlat3.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "STEREO_MULTIVIEW_ON" }
"// 12099 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "LIGHTPROBE_SH" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
mediump vec4 u_xlat16_2;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
float u_xlat5;
float u_xlat15;
bool u_xlatb15;
float u_xlat16;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat5 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat5;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyw = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat0.xyw;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat15 = max(abs(u_xlat1.z), 0.25);
    u_xlat15 = u_xlat15 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat15);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat15) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb15 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb15)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD6.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat0 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat0;
    u_xlat1.x = u_xlat0.z * unity_FogParams.x;
    u_xlat1.x = u_xlat1.x * (-u_xlat1.x);
    vs_TEXCOORD4 = exp2(u_xlat1.x);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat16 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat16 = inversesqrt(u_xlat16);
    u_xlat1.xyz = vec3(u_xlat16) * u_xlat1.xyz;
    u_xlat2.x = dot(u_xlat1.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
    u_xlat2.xyz = u_xlat2.xxx * _LightColor0.xyz;
    vs_TEXCOORD1.xyz = u_xlat2.xyz;
    u_xlat16_3.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_3.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_3.x);
    u_xlat16_2 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_2);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_2);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_2);
    u_xlat16_3.xyz = unity_SHC.xyz * u_xlat16_3.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_4.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_4.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_4.z = dot(unity_SHAb, u_xlat1);
    vs_TEXCOORD7.xyz = u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat16_3.xyz + u_xlat16_4.xyz;
    u_xlat0.y = u_xlat0.y * _ProjectionParams.x;
    u_xlat1.xzw = u_xlat0.xwy * vec3(0.5, 0.5, 0.5);
    vs_TEXCOORD3.zw = u_xlat0.zw;
    vs_TEXCOORD3.xy = u_xlat1.zz + u_xlat1.xw;
    vs_TEXCOORD8 = in_COLOR0.x;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD4;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
vec2 u_xlat14;
float u_xlat15;
mediump float u_xlat16_24;
vec2 u_xlat26;
ivec2 u_xlati26;
bvec2 u_xlatb26;
vec2 u_xlat30;
float u_xlat33;
mediump float u_xlat16_34;
float u_xlat36;
bool u_xlatb36;
float u_xlat37;
float u_xlat38;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat0.xyz = vec3(u_xlat33) * u_xlat0.xyz;
    u_xlat33 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat3.xyz = vec3(u_xlat33) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat33) + _WorldSpaceLightPos0.xyz;
    u_xlat33 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat4.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat33 = clamp(u_xlat33, 0.0, 1.0);
    u_xlat33 = log2(u_xlat33);
    u_xlat33 = u_xlat33 * 10.0;
    u_xlat33 = exp2(u_xlat33);
    u_xlat33 = u_xlat33 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat36 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat36 * u_xlat36;
    u_xlat36 = u_xlat36 * u_xlat4.x;
    u_xlat36 = u_xlat36 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_34 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_34 = min(u_xlat16_34, 1.0);
        u_xlat16_34 = (-u_xlat16_34) + 1.0;
        u_xlat16_24 = sqrt(u_xlat16_34);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat15 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat15;
        u_xlat15 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat37 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat5.xyz = vec3(u_xlat37) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat30.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat30.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat30.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat37 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat38 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat37 = max(u_xlat37, u_xlat38);
        u_xlat37 = max(u_xlat37, 9.99999996e-13);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat37) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_24) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat15) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat15 = u_xlat15 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat15) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat15 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat5.xy = vec2(u_xlat15) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat15) + u_xlat3.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = vec3(u_xlat15) * u_xlat6.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat38 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat38 = inversesqrt(u_xlat38);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat38) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat14.x = log2(u_xlat15);
        u_xlat14.xy = u_xlat14.xx * vec2(260.0, 40.0);
        u_xlat14.xy = exp2(u_xlat14.xy);
        u_xlat14.xy = u_xlat14.xy * vec2(0.899999976, 0.0900000036);
        u_xlat14.x = u_xlat14.y + u_xlat14.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat14.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat14.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat14.x = max(u_xlat14.x, 0.0299999993);
        u_xlat14.x = min(u_xlat14.x, 0.800000012);
        u_xlat3.x = u_xlat14.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = _LightColor0.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_10.xyz;
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat36 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat36);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb36 = _Fade<0.999000013;
    if(u_xlatb36){
        u_xlat26.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat26.xyxx, (-u_xlat26.xyxx)).xy;
        u_xlat26.xy = fract(u_xlat26.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat26;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat26.x : (-u_xlat26.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat26.y : (-u_xlat26.y);
            u_xlat26 = hlslcc_movcTemp;
        }
        u_xlat26.xy = u_xlat26.xy * vec2(4.0, 4.0);
        u_xlati26.xy = ivec2(u_xlat26.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati26.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati26.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati26.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = (-u_xlat36) * 0.0625 + _Fade;
        u_xlatb36 = u_xlat36<0.0;
        if(u_xlatb36){discard;}
    }
    u_xlatb36 = 1.0<_RetroColorLevels;
    if(u_xlatb36){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb26.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb26.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb26.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = u_xlat36 * 0.0625 + -0.5;
        u_xlat36 = u_xlat36 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat36);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat36 = vs_TEXCOORD4;
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat3.xyz = u_xlat3.xyz + (-unity_FogColor.xyz);
    u_xlat3.xyz = vec3(u_xlat36) * u_xlat3.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "LIGHTPROBE_SH" }
"// 11767 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec3 u_xlat16_3;
mediump vec4 u_xlat16_4;
mediump vec3 u_xlat16_5;
vec4 u_xlat6;
float u_xlat7;
float u_xlat21;
int u_xlati21;
uint u_xlatu21;
bool u_xlatb21;
float u_xlat22;
mediump float u_xlat16_24;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat7 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat7;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyw = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat0.xyw;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    if(u_xlatb21){
        u_xlati21 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati21 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati21].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati21 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati21 + 3)].xyz;
        u_xlat22 = max(abs(u_xlat1.z), 0.25);
        u_xlat22 = u_xlat22 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat22);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat22) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati21 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati21].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati21 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati21 + 3)].xyz;
    }
    u_xlati21 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati21 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati21] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati21 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati21 + 3)];
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat21 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat21 = inversesqrt(u_xlat21);
    u_xlat2.xyz = vec3(u_xlat21) * u_xlat2.xyz;
    u_xlatu21 = gl_ViewID_OVR;
    vs_TEXCOORD6.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu21)].xyz;
    u_xlat0.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.xyz = u_xlat0.xxx * _LightColor0.xyz;
    u_xlat2.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat2);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat2);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat2);
    u_xlat16_4 = u_xlat2.yzzx * u_xlat2.xyzz;
    u_xlat16_5.x = dot(unity_SHBr, u_xlat16_4);
    u_xlat16_5.y = dot(unity_SHBg, u_xlat16_4);
    u_xlat16_5.z = dot(unity_SHBb, u_xlat16_4);
    u_xlat16_24 = u_xlat2.y * u_xlat2.y;
    u_xlat16_24 = u_xlat2.x * u_xlat2.x + (-u_xlat16_24);
    u_xlat16_4.xyz = unity_SHC.xyz * vec3(u_xlat16_24) + u_xlat16_5.xyz;
    vs_TEXCOORD2.xyz = u_xlat16_3.xyz + u_xlat16_4.xyz;
    u_xlat6.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat21 = u_xlat1.y * _ProjectionParams.x;
    u_xlat6.w = u_xlat21 * 0.5;
    vs_TEXCOORD3.xy = u_xlat6.zz + u_xlat6.xw;
    u_xlat21 = u_xlat1.z * unity_FogParams.x;
    u_xlat21 = u_xlat21 * (-u_xlat21);
    vs_TEXCOORD4 = exp2(u_xlat21);
    gl_Position = u_xlat1;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    vs_TEXCOORD3.zw = u_xlat1.zw;
    vs_TEXCOORD7.xyz = u_xlat2.xyz;
    vs_TEXCOORD8 = in_COLOR0.x;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD4;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
vec2 u_xlat14;
float u_xlat15;
mediump float u_xlat16_24;
vec2 u_xlat26;
ivec2 u_xlati26;
bvec2 u_xlatb26;
vec2 u_xlat30;
float u_xlat33;
mediump float u_xlat16_34;
float u_xlat36;
bool u_xlatb36;
float u_xlat37;
float u_xlat38;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat0.xyz = vec3(u_xlat33) * u_xlat0.xyz;
    u_xlat33 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat3.xyz = vec3(u_xlat33) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat33) + _WorldSpaceLightPos0.xyz;
    u_xlat33 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat4.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat33 = clamp(u_xlat33, 0.0, 1.0);
    u_xlat33 = log2(u_xlat33);
    u_xlat33 = u_xlat33 * 10.0;
    u_xlat33 = exp2(u_xlat33);
    u_xlat33 = u_xlat33 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat36 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat36 * u_xlat36;
    u_xlat36 = u_xlat36 * u_xlat4.x;
    u_xlat36 = u_xlat36 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_34 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_34 = min(u_xlat16_34, 1.0);
        u_xlat16_34 = (-u_xlat16_34) + 1.0;
        u_xlat16_24 = sqrt(u_xlat16_34);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat15 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat15;
        u_xlat15 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat37 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat5.xyz = vec3(u_xlat37) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat30.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat30.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat30.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat37 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat38 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat37 = max(u_xlat37, u_xlat38);
        u_xlat37 = max(u_xlat37, 9.99999996e-13);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat37) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_24) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat15) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat15 = u_xlat15 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat15) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat15 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat5.xy = vec2(u_xlat15) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat15) + u_xlat3.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = vec3(u_xlat15) * u_xlat6.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat38 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat38 = inversesqrt(u_xlat38);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat38) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat14.x = log2(u_xlat15);
        u_xlat14.xy = u_xlat14.xx * vec2(260.0, 40.0);
        u_xlat14.xy = exp2(u_xlat14.xy);
        u_xlat14.xy = u_xlat14.xy * vec2(0.899999976, 0.0900000036);
        u_xlat14.x = u_xlat14.y + u_xlat14.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat14.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat14.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat14.x = max(u_xlat14.x, 0.0299999993);
        u_xlat14.x = min(u_xlat14.x, 0.800000012);
        u_xlat3.x = u_xlat14.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = _LightColor0.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_10.xyz;
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat36 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat36);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb36 = _Fade<0.999000013;
    if(u_xlatb36){
        u_xlat26.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat26.xyxx, (-u_xlat26.xyxx)).xy;
        u_xlat26.xy = fract(u_xlat26.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat26;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat26.x : (-u_xlat26.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat26.y : (-u_xlat26.y);
            u_xlat26 = hlslcc_movcTemp;
        }
        u_xlat26.xy = u_xlat26.xy * vec2(4.0, 4.0);
        u_xlati26.xy = ivec2(u_xlat26.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati26.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati26.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati26.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = (-u_xlat36) * 0.0625 + _Fade;
        u_xlatb36 = u_xlat36<0.0;
        if(u_xlatb36){discard;}
    }
    u_xlatb36 = 1.0<_RetroColorLevels;
    if(u_xlatb36){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb26.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb26.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb26.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = u_xlat36 * 0.0625 + -0.5;
        u_xlat36 = u_xlat36 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat36);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat36 = vs_TEXCOORD4;
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat3.xyz = u_xlat3.xyz + (-unity_FogColor.xyz);
    u_xlat3.xyz = vec3(u_xlat36) * u_xlat3.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" }
"// 12099 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "SHADOWS_SCREEN" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
vec3 u_xlat3;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
float u_xlat6;
float u_xlat18;
bool u_xlatb18;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat6 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat6;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat1.zzz + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat18 = max(abs(u_xlat2.z), 0.25);
    u_xlat18 = u_xlat18 * _RetroSnap;
    u_xlat2.xy = u_xlat2.xy / vec2(u_xlat18);
    u_xlat2.xy = roundEven(u_xlat2.xy);
    u_xlat2.xy = vec2(u_xlat18) * u_xlat2.xy;
    u_xlat3.xyz = u_xlat2.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat2.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat2.xxx + u_xlat3.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat2.zzz + u_xlat2.xyw;
    u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb18 = 0.0<_RetroSnap;
    u_xlat1.xyz = (bool(u_xlatb18)) ? u_xlat2.xyz : u_xlat1.xyz;
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat2;
    vs_TEXCOORD6.xyz = (-u_xlat1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat1 = u_xlat2 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    u_xlat18 = u_xlat1.z * unity_FogParams.x;
    u_xlat18 = u_xlat18 * (-u_xlat18);
    vs_TEXCOORD4 = exp2(u_xlat18);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat2.xyz = vec3(u_xlat18) * u_xlat2.xyz;
    u_xlat18 = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat18 = clamp(u_xlat18, 0.0, 1.0);
    u_xlat3.xyz = vec3(u_xlat18) * _LightColor0.xyz;
    vs_TEXCOORD1.xyz = u_xlat3.xyz;
    u_xlat16_4.x = u_xlat2.y * u_xlat2.y;
    u_xlat16_4.x = u_xlat2.x * u_xlat2.x + (-u_xlat16_4.x);
    u_xlat16_3 = u_xlat2.yzzx * u_xlat2.xyzz;
    u_xlat16_5.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_5.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_5.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_4.xyz = unity_SHC.xyz * u_xlat16_4.xxx + u_xlat16_5.xyz;
    u_xlat2.w = 1.0;
    u_xlat16_5.x = dot(unity_SHAr, u_xlat2);
    u_xlat16_5.y = dot(unity_SHAg, u_xlat2);
    u_xlat16_5.z = dot(unity_SHAb, u_xlat2);
    vs_TEXCOORD7.xyz = u_xlat2.xyz;
    vs_TEXCOORD2.xyz = u_xlat16_4.xyz + u_xlat16_5.xyz;
    u_xlat18 = u_xlat1.y * _ProjectionParams.x;
    u_xlat2.w = u_xlat18 * 0.5;
    u_xlat2.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD3.zw = u_xlat1.zw;
    vs_TEXCOORD3.xy = u_xlat2.zz + u_xlat2.xw;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD8 = in_COLOR0.x;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
UNITY_LOCATION(3) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(4) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD4;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
mediump vec3 u_xlat16_11;
vec2 u_xlat15;
float u_xlat16;
mediump float u_xlat16_26;
vec2 u_xlat28;
ivec2 u_xlati28;
bvec2 u_xlatb28;
vec2 u_xlat32;
float u_xlat36;
mediump float u_xlat16_37;
float u_xlat39;
bool u_xlatb39;
float u_xlat40;
float u_xlat41;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat0.xyz = vec3(u_xlat36) * u_xlat0.xyz;
    u_xlat36 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat3.xyz = vec3(u_xlat36) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat36) + _WorldSpaceLightPos0.xyz;
    u_xlat36 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat4.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat36 = log2(u_xlat36);
    u_xlat36 = u_xlat36 * 10.0;
    u_xlat36 = exp2(u_xlat36);
    u_xlat36 = u_xlat36 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat39 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat39 * u_xlat39;
    u_xlat39 = u_xlat39 * u_xlat4.x;
    u_xlat39 = u_xlat39 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_37 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_37 = min(u_xlat16_37, 1.0);
        u_xlat16_37 = (-u_xlat16_37) + 1.0;
        u_xlat16_26 = sqrt(u_xlat16_37);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat16 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat16;
        u_xlat16 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat40 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat5.xyz = vec3(u_xlat40) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat32.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat32.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat32.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat40 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat41 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat40 = max(u_xlat40, u_xlat41);
        u_xlat40 = max(u_xlat40, 9.99999996e-13);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat40) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_26) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat16) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat16 = u_xlat16 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat16) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat16 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat5.xy = vec2(u_xlat16) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat16) + u_xlat3.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = vec3(u_xlat16) * u_xlat6.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat41 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat41 = inversesqrt(u_xlat41);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat41) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat15.x = log2(u_xlat16);
        u_xlat15.xy = u_xlat15.xx * vec2(260.0, 40.0);
        u_xlat15.xy = exp2(u_xlat15.xy);
        u_xlat15.xy = u_xlat15.xy * vec2(0.899999976, 0.0900000036);
        u_xlat15.x = u_xlat15.y + u_xlat15.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat15.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat15.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat15.x = max(u_xlat15.x, 0.0299999993);
        u_xlat15.x = min(u_xlat15.x, 0.800000012);
        u_xlat3.x = u_xlat15.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat4.x = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat4.x = u_xlat4.x * u_xlat16 + _LightShadowData.x;
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz * u_xlat4.xxx + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = u_xlat4.xxx * _LightColor0.xyz;
    u_xlat16_11.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = u_xlat16_10.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_11.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat39) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat39 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat39);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb39 = _Fade<0.999000013;
    if(u_xlatb39){
        u_xlat28.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat28.xyxx, (-u_xlat28.xyxx)).xy;
        u_xlat28.xy = fract(u_xlat28.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat28;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat28.x : (-u_xlat28.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat28.y : (-u_xlat28.y);
            u_xlat28 = hlslcc_movcTemp;
        }
        u_xlat28.xy = u_xlat28.xy * vec2(4.0, 4.0);
        u_xlati28.xy = ivec2(u_xlat28.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati28.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati28.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati28.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = (-u_xlat39) * 0.0625 + _Fade;
        u_xlatb39 = u_xlat39<0.0;
        if(u_xlatb39){discard;}
    }
    u_xlatb39 = 1.0<_RetroColorLevels;
    if(u_xlatb39){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb28.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb28.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb28.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = u_xlat39 * 0.0625 + -0.5;
        u_xlat39 = u_xlat39 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat39);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat39 = vs_TEXCOORD4;
    u_xlat39 = clamp(u_xlat39, 0.0, 1.0);
    u_xlat3.xyz = u_xlat3.xyz + (-unity_FogColor.xyz);
    u_xlat3.xyz = vec3(u_xlat39) * u_xlat3.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "SHADOWS_SCREEN" }
"// 12307 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec3 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
vec4 u_xlat4;
mediump vec3 u_xlat16_4;
mediump vec4 u_xlat16_5;
mediump vec3 u_xlat16_6;
vec4 u_xlat7;
float u_xlat8;
float u_xlat24;
int u_xlati24;
uint u_xlatu24;
bool u_xlatb24;
float u_xlat25;
mediump float u_xlat16_28;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat8 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat8;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlatb24 = 0.0<_RetroSnap;
    if(u_xlatb24){
        u_xlati24 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 1)].xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati24].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 2)].xyz * u_xlat1.zzz + u_xlat2.xyz;
        u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 3)].xyz;
        u_xlat25 = max(abs(u_xlat2.z), 0.25);
        u_xlat25 = u_xlat25 * _RetroSnap;
        u_xlat2.xy = u_xlat2.xy / vec2(u_xlat25);
        u_xlat2.xy = roundEven(u_xlat2.xy);
        u_xlat2.xy = vec2(u_xlat25) * u_xlat2.xy;
        u_xlat3.xyz = u_xlat2.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 1)].xyz;
        u_xlat2.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati24].xyz * u_xlat2.xxx + u_xlat3.xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 2)].xyz * u_xlat2.zzz + u_xlat2.xyw;
        u_xlat1.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 3)].xyz;
    }
    u_xlati24 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati24] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 2)] * u_xlat1.zzzz + u_xlat2;
    u_xlat2 = u_xlat2 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 3)];
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat24 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat3.xyz = vec3(u_xlat24) * u_xlat3.xyz;
    u_xlatu24 = gl_ViewID_OVR;
    vs_TEXCOORD6.xyz = (-u_xlat1.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu24)].xyz;
    u_xlat24 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat1.xyz = vec3(u_xlat24) * _LightColor0.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_4.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_4.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_4.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_5 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_5);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_5);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_5);
    u_xlat16_28 = u_xlat3.y * u_xlat3.y;
    u_xlat16_28 = u_xlat3.x * u_xlat3.x + (-u_xlat16_28);
    u_xlat16_5.xyz = unity_SHC.xyz * vec3(u_xlat16_28) + u_xlat16_6.xyz;
    vs_TEXCOORD2.xyz = u_xlat16_4.xyz + u_xlat16_5.xyz;
    u_xlat7.xz = u_xlat2.xw * vec2(0.5, 0.5);
    u_xlat24 = u_xlat2.y * _ProjectionParams.x;
    u_xlat7.w = u_xlat24 * 0.5;
    vs_TEXCOORD3.xy = u_xlat7.zz + u_xlat7.xw;
    u_xlat4 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat4 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat4;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat4;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat4 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat4;
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat4;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat4;
    u_xlat0.x = u_xlat2.z * unity_FogParams.x;
    u_xlat0.x = u_xlat0.x * (-u_xlat0.x);
    vs_TEXCOORD4 = exp2(u_xlat0.x);
    gl_Position = u_xlat2;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat1.xyz;
    vs_TEXCOORD3.zw = u_xlat2.zw;
    vs_TEXCOORD7.xyz = u_xlat3.xyz;
    vs_TEXCOORD8 = in_COLOR0.x;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
UNITY_LOCATION(3) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(4) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD4;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
mediump vec3 u_xlat16_11;
vec2 u_xlat15;
float u_xlat16;
mediump float u_xlat16_26;
vec2 u_xlat28;
ivec2 u_xlati28;
bvec2 u_xlatb28;
vec2 u_xlat32;
float u_xlat36;
mediump float u_xlat16_37;
float u_xlat39;
bool u_xlatb39;
float u_xlat40;
float u_xlat41;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat0.xyz = vec3(u_xlat36) * u_xlat0.xyz;
    u_xlat36 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat3.xyz = vec3(u_xlat36) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat36) + _WorldSpaceLightPos0.xyz;
    u_xlat36 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat4.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat36 = log2(u_xlat36);
    u_xlat36 = u_xlat36 * 10.0;
    u_xlat36 = exp2(u_xlat36);
    u_xlat36 = u_xlat36 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat39 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat39 * u_xlat39;
    u_xlat39 = u_xlat39 * u_xlat4.x;
    u_xlat39 = u_xlat39 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_37 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_37 = min(u_xlat16_37, 1.0);
        u_xlat16_37 = (-u_xlat16_37) + 1.0;
        u_xlat16_26 = sqrt(u_xlat16_37);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat16 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat16;
        u_xlat16 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat40 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat5.xyz = vec3(u_xlat40) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat32.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat32.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat32.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat40 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat41 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat40 = max(u_xlat40, u_xlat41);
        u_xlat40 = max(u_xlat40, 9.99999996e-13);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat40) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_26) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat16) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat16 = u_xlat16 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat16) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat16 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat5.xy = vec2(u_xlat16) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat16) + u_xlat3.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = vec3(u_xlat16) * u_xlat6.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat41 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat41 = inversesqrt(u_xlat41);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat41) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat15.x = log2(u_xlat16);
        u_xlat15.xy = u_xlat15.xx * vec2(260.0, 40.0);
        u_xlat15.xy = exp2(u_xlat15.xy);
        u_xlat15.xy = u_xlat15.xy * vec2(0.899999976, 0.0900000036);
        u_xlat15.x = u_xlat15.y + u_xlat15.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat15.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat15.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat15.x = max(u_xlat15.x, 0.0299999993);
        u_xlat15.x = min(u_xlat15.x, 0.800000012);
        u_xlat3.x = u_xlat15.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat4.x = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat4.x = u_xlat4.x * u_xlat16 + _LightShadowData.x;
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz * u_xlat4.xxx + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = u_xlat4.xxx * _LightColor0.xyz;
    u_xlat16_11.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = u_xlat16_10.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_11.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat39) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat39 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat39);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb39 = _Fade<0.999000013;
    if(u_xlatb39){
        u_xlat28.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat28.xyxx, (-u_xlat28.xyxx)).xy;
        u_xlat28.xy = fract(u_xlat28.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat28;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat28.x : (-u_xlat28.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat28.y : (-u_xlat28.y);
            u_xlat28 = hlslcc_movcTemp;
        }
        u_xlat28.xy = u_xlat28.xy * vec2(4.0, 4.0);
        u_xlati28.xy = ivec2(u_xlat28.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati28.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati28.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati28.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = (-u_xlat39) * 0.0625 + _Fade;
        u_xlatb39 = u_xlat39<0.0;
        if(u_xlatb39){discard;}
    }
    u_xlatb39 = 1.0<_RetroColorLevels;
    if(u_xlatb39){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb28.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb28.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb28.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = u_xlat39 * 0.0625 + -0.5;
        u_xlat39 = u_xlat39 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat39);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat39 = vs_TEXCOORD4;
    u_xlat39 = clamp(u_xlat39, 0.0, 1.0);
    u_xlat3.xyz = u_xlat3.xyz + (-unity_FogColor.xyz);
    u_xlat3.xyz = vec3(u_xlat39) * u_xlat3.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
"// 12655 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "SHADOWS_SCREEN" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
vec3 u_xlat3;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
float u_xlat6;
float u_xlat18;
bool u_xlatb18;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat6 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat6;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat1.zzz + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat18 = max(abs(u_xlat2.z), 0.25);
    u_xlat18 = u_xlat18 * _RetroSnap;
    u_xlat2.xy = u_xlat2.xy / vec2(u_xlat18);
    u_xlat2.xy = roundEven(u_xlat2.xy);
    u_xlat2.xy = vec2(u_xlat18) * u_xlat2.xy;
    u_xlat3.xyz = u_xlat2.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat2.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat2.xxx + u_xlat3.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat2.zzz + u_xlat2.xyw;
    u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb18 = 0.0<_RetroSnap;
    u_xlat1.xyz = (bool(u_xlatb18)) ? u_xlat2.xyz : u_xlat1.xyz;
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat2;
    vs_TEXCOORD6.xyz = (-u_xlat1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat1 = u_xlat2 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    u_xlat18 = u_xlat1.z * unity_FogParams.x;
    u_xlat18 = u_xlat18 * (-u_xlat18);
    vs_TEXCOORD4 = exp2(u_xlat18);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat2.xyz = vec3(u_xlat18) * u_xlat2.xyz;
    u_xlat18 = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat18 = clamp(u_xlat18, 0.0, 1.0);
    u_xlat3.xyz = vec3(u_xlat18) * _LightColor0.xyz;
    vs_TEXCOORD1.xyz = u_xlat3.xyz;
    u_xlat16_4.x = u_xlat2.y * u_xlat2.y;
    u_xlat16_4.x = u_xlat2.x * u_xlat2.x + (-u_xlat16_4.x);
    u_xlat16_3 = u_xlat2.yzzx * u_xlat2.xyzz;
    u_xlat16_5.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_5.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_5.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_4.xyz = unity_SHC.xyz * u_xlat16_4.xxx + u_xlat16_5.xyz;
    u_xlat2.w = 1.0;
    u_xlat16_5.x = dot(unity_SHAr, u_xlat2);
    u_xlat16_5.y = dot(unity_SHAg, u_xlat2);
    u_xlat16_5.z = dot(unity_SHAb, u_xlat2);
    vs_TEXCOORD7.xyz = u_xlat2.xyz;
    vs_TEXCOORD2.xyz = u_xlat16_4.xyz + u_xlat16_5.xyz;
    u_xlat18 = u_xlat1.y * _ProjectionParams.x;
    u_xlat2.w = u_xlat18 * 0.5;
    u_xlat2.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD3.zw = u_xlat1.zw;
    vs_TEXCOORD3.xy = u_xlat2.zz + u_xlat2.xw;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD8 = in_COLOR0.x;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
UNITY_LOCATION(3) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(4) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD4;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
mediump vec3 u_xlat16_11;
vec2 u_xlat15;
float u_xlat16;
mediump float u_xlat16_26;
vec2 u_xlat28;
ivec2 u_xlati28;
bvec2 u_xlatb28;
vec2 u_xlat32;
float u_xlat36;
mediump float u_xlat16_37;
float u_xlat39;
bool u_xlatb39;
float u_xlat40;
float u_xlat41;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat0.xyz = vec3(u_xlat36) * u_xlat0.xyz;
    u_xlat36 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat3.xyz = vec3(u_xlat36) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat36) + _WorldSpaceLightPos0.xyz;
    u_xlat36 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat4.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat36 = log2(u_xlat36);
    u_xlat36 = u_xlat36 * 10.0;
    u_xlat36 = exp2(u_xlat36);
    u_xlat36 = u_xlat36 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat39 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat39 * u_xlat39;
    u_xlat39 = u_xlat39 * u_xlat4.x;
    u_xlat39 = u_xlat39 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_37 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_37 = min(u_xlat16_37, 1.0);
        u_xlat16_37 = (-u_xlat16_37) + 1.0;
        u_xlat16_26 = sqrt(u_xlat16_37);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat16 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat16;
        u_xlat16 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat40 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat5.xyz = vec3(u_xlat40) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat32.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat32.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat32.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat40 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat41 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat40 = max(u_xlat40, u_xlat41);
        u_xlat40 = max(u_xlat40, 9.99999996e-13);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat40) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_26) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat16) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat16 = u_xlat16 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat16) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat16 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat5.xy = vec2(u_xlat16) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat16) + u_xlat3.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = vec3(u_xlat16) * u_xlat6.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat41 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat41 = inversesqrt(u_xlat41);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat41) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat15.x = log2(u_xlat16);
        u_xlat15.xy = u_xlat15.xx * vec2(260.0, 40.0);
        u_xlat15.xy = exp2(u_xlat15.xy);
        u_xlat15.xy = u_xlat15.xy * vec2(0.899999976, 0.0900000036);
        u_xlat15.x = u_xlat15.y + u_xlat15.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat15.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat15.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat15.x = max(u_xlat15.x, 0.0299999993);
        u_xlat15.x = min(u_xlat15.x, 0.800000012);
        u_xlat3.x = u_xlat15.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat4.x = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat4.x = u_xlat4.x * u_xlat16 + _LightShadowData.x;
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz * u_xlat4.xxx + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = u_xlat4.xxx * _LightColor0.xyz;
    u_xlat16_11.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = u_xlat16_10.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_11.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat39) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat39 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat39);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb39 = _Fade<0.999000013;
    if(u_xlatb39){
        u_xlat28.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat28.xyxx, (-u_xlat28.xyxx)).xy;
        u_xlat28.xy = fract(u_xlat28.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat28;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat28.x : (-u_xlat28.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat28.y : (-u_xlat28.y);
            u_xlat28 = hlslcc_movcTemp;
        }
        u_xlat28.xy = u_xlat28.xy * vec2(4.0, 4.0);
        u_xlati28.xy = ivec2(u_xlat28.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati28.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati28.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati28.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = (-u_xlat39) * 0.0625 + _Fade;
        u_xlatb39 = u_xlat39<0.0;
        if(u_xlatb39){discard;}
    }
    u_xlatb39 = 1.0<_RetroColorLevels;
    if(u_xlatb39){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb28.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb28.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb28.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = u_xlat39 * 0.0625 + -0.5;
        u_xlat39 = u_xlat39 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat39);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat39 = vs_TEXCOORD4;
    u_xlat39 = clamp(u_xlat39, 0.0, 1.0);
    u_xlat3.xyz = u_xlat3.xyz + (-unity_FogColor.xyz);
    u_xlat3.xyz = vec3(u_xlat39) * u_xlat3.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "SHADOWS_SCREEN" }
"// 12307 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec3 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
vec4 u_xlat4;
mediump vec3 u_xlat16_4;
mediump vec4 u_xlat16_5;
mediump vec3 u_xlat16_6;
vec4 u_xlat7;
float u_xlat8;
float u_xlat24;
int u_xlati24;
uint u_xlatu24;
bool u_xlatb24;
float u_xlat25;
mediump float u_xlat16_28;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat8 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat8;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlatb24 = 0.0<_RetroSnap;
    if(u_xlatb24){
        u_xlati24 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 1)].xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati24].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 2)].xyz * u_xlat1.zzz + u_xlat2.xyz;
        u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 3)].xyz;
        u_xlat25 = max(abs(u_xlat2.z), 0.25);
        u_xlat25 = u_xlat25 * _RetroSnap;
        u_xlat2.xy = u_xlat2.xy / vec2(u_xlat25);
        u_xlat2.xy = roundEven(u_xlat2.xy);
        u_xlat2.xy = vec2(u_xlat25) * u_xlat2.xy;
        u_xlat3.xyz = u_xlat2.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 1)].xyz;
        u_xlat2.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati24].xyz * u_xlat2.xxx + u_xlat3.xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 2)].xyz * u_xlat2.zzz + u_xlat2.xyw;
        u_xlat1.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 3)].xyz;
    }
    u_xlati24 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati24] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 2)] * u_xlat1.zzzz + u_xlat2;
    u_xlat2 = u_xlat2 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 3)];
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat24 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat3.xyz = vec3(u_xlat24) * u_xlat3.xyz;
    u_xlatu24 = gl_ViewID_OVR;
    vs_TEXCOORD6.xyz = (-u_xlat1.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu24)].xyz;
    u_xlat24 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat1.xyz = vec3(u_xlat24) * _LightColor0.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_4.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_4.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_4.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_5 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_5);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_5);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_5);
    u_xlat16_28 = u_xlat3.y * u_xlat3.y;
    u_xlat16_28 = u_xlat3.x * u_xlat3.x + (-u_xlat16_28);
    u_xlat16_5.xyz = unity_SHC.xyz * vec3(u_xlat16_28) + u_xlat16_6.xyz;
    vs_TEXCOORD2.xyz = u_xlat16_4.xyz + u_xlat16_5.xyz;
    u_xlat7.xz = u_xlat2.xw * vec2(0.5, 0.5);
    u_xlat24 = u_xlat2.y * _ProjectionParams.x;
    u_xlat7.w = u_xlat24 * 0.5;
    vs_TEXCOORD3.xy = u_xlat7.zz + u_xlat7.xw;
    u_xlat4 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat4 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat4;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat4;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat4 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat4;
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat4;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat4;
    u_xlat0.x = u_xlat2.z * unity_FogParams.x;
    u_xlat0.x = u_xlat0.x * (-u_xlat0.x);
    vs_TEXCOORD4 = exp2(u_xlat0.x);
    gl_Position = u_xlat2;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat1.xyz;
    vs_TEXCOORD3.zw = u_xlat2.zw;
    vs_TEXCOORD7.xyz = u_xlat3.xyz;
    vs_TEXCOORD8 = in_COLOR0.x;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
UNITY_LOCATION(3) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(4) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD4;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
mediump vec3 u_xlat16_11;
vec2 u_xlat15;
float u_xlat16;
mediump float u_xlat16_26;
vec2 u_xlat28;
ivec2 u_xlati28;
bvec2 u_xlatb28;
vec2 u_xlat32;
float u_xlat36;
mediump float u_xlat16_37;
float u_xlat39;
bool u_xlatb39;
float u_xlat40;
float u_xlat41;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat0.xyz = vec3(u_xlat36) * u_xlat0.xyz;
    u_xlat36 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat3.xyz = vec3(u_xlat36) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat36) + _WorldSpaceLightPos0.xyz;
    u_xlat36 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat4.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat36 = log2(u_xlat36);
    u_xlat36 = u_xlat36 * 10.0;
    u_xlat36 = exp2(u_xlat36);
    u_xlat36 = u_xlat36 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat39 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat39 * u_xlat39;
    u_xlat39 = u_xlat39 * u_xlat4.x;
    u_xlat39 = u_xlat39 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_37 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_37 = min(u_xlat16_37, 1.0);
        u_xlat16_37 = (-u_xlat16_37) + 1.0;
        u_xlat16_26 = sqrt(u_xlat16_37);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat16 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat16;
        u_xlat16 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat40 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat5.xyz = vec3(u_xlat40) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat32.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat32.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat32.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat40 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat41 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat40 = max(u_xlat40, u_xlat41);
        u_xlat40 = max(u_xlat40, 9.99999996e-13);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat40) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_26) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat16) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat16 = u_xlat16 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat16) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat16 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat5.xy = vec2(u_xlat16) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat16) + u_xlat3.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = vec3(u_xlat16) * u_xlat6.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat41 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat41 = inversesqrt(u_xlat41);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat41) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat15.x = log2(u_xlat16);
        u_xlat15.xy = u_xlat15.xx * vec2(260.0, 40.0);
        u_xlat15.xy = exp2(u_xlat15.xy);
        u_xlat15.xy = u_xlat15.xy * vec2(0.899999976, 0.0900000036);
        u_xlat15.x = u_xlat15.y + u_xlat15.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat15.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat15.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat15.x = max(u_xlat15.x, 0.0299999993);
        u_xlat15.x = min(u_xlat15.x, 0.800000012);
        u_xlat3.x = u_xlat15.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat4.x = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat4.x = u_xlat4.x * u_xlat16 + _LightShadowData.x;
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz * u_xlat4.xxx + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = u_xlat4.xxx * _LightColor0.xyz;
    u_xlat16_11.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = u_xlat16_10.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_11.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat39) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat39 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat39);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb39 = _Fade<0.999000013;
    if(u_xlatb39){
        u_xlat28.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat28.xyxx, (-u_xlat28.xyxx)).xy;
        u_xlat28.xy = fract(u_xlat28.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat28;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat28.x : (-u_xlat28.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat28.y : (-u_xlat28.y);
            u_xlat28 = hlslcc_movcTemp;
        }
        u_xlat28.xy = u_xlat28.xy * vec2(4.0, 4.0);
        u_xlati28.xy = ivec2(u_xlat28.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati28.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati28.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati28.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = (-u_xlat39) * 0.0625 + _Fade;
        u_xlatb39 = u_xlat39<0.0;
        if(u_xlatb39){discard;}
    }
    u_xlatb39 = 1.0<_RetroColorLevels;
    if(u_xlatb39){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb28.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb28.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb28.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = u_xlat39 * 0.0625 + -0.5;
        u_xlat39 = u_xlat39 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat39);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat39 = vs_TEXCOORD4;
    u_xlat39 = clamp(u_xlat39, 0.0, 1.0);
    u_xlat3.xyz = u_xlat3.xyz + (-unity_FogColor.xyz);
    u_xlat3.xyz = vec3(u_xlat39) * u_xlat3.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
"// 12655 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "SHADOWS_SCREEN" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
vec3 u_xlat3;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
float u_xlat6;
float u_xlat18;
bool u_xlatb18;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat6 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat6;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat1.zzz + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat18 = max(abs(u_xlat2.z), 0.25);
    u_xlat18 = u_xlat18 * _RetroSnap;
    u_xlat2.xy = u_xlat2.xy / vec2(u_xlat18);
    u_xlat2.xy = roundEven(u_xlat2.xy);
    u_xlat2.xy = vec2(u_xlat18) * u_xlat2.xy;
    u_xlat3.xyz = u_xlat2.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat2.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat2.xxx + u_xlat3.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat2.zzz + u_xlat2.xyw;
    u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb18 = 0.0<_RetroSnap;
    u_xlat1.xyz = (bool(u_xlatb18)) ? u_xlat2.xyz : u_xlat1.xyz;
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat2;
    vs_TEXCOORD6.xyz = (-u_xlat1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat1 = u_xlat2 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    u_xlat18 = u_xlat1.z * unity_FogParams.x;
    u_xlat18 = u_xlat18 * (-u_xlat18);
    vs_TEXCOORD4 = exp2(u_xlat18);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat2.xyz = vec3(u_xlat18) * u_xlat2.xyz;
    u_xlat18 = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat18 = clamp(u_xlat18, 0.0, 1.0);
    u_xlat3.xyz = vec3(u_xlat18) * _LightColor0.xyz;
    vs_TEXCOORD1.xyz = u_xlat3.xyz;
    u_xlat16_4.x = u_xlat2.y * u_xlat2.y;
    u_xlat16_4.x = u_xlat2.x * u_xlat2.x + (-u_xlat16_4.x);
    u_xlat16_3 = u_xlat2.yzzx * u_xlat2.xyzz;
    u_xlat16_5.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_5.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_5.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_4.xyz = unity_SHC.xyz * u_xlat16_4.xxx + u_xlat16_5.xyz;
    u_xlat2.w = 1.0;
    u_xlat16_5.x = dot(unity_SHAr, u_xlat2);
    u_xlat16_5.y = dot(unity_SHAg, u_xlat2);
    u_xlat16_5.z = dot(unity_SHAb, u_xlat2);
    vs_TEXCOORD7.xyz = u_xlat2.xyz;
    vs_TEXCOORD2.xyz = u_xlat16_4.xyz + u_xlat16_5.xyz;
    u_xlat18 = u_xlat1.y * _ProjectionParams.x;
    u_xlat2.w = u_xlat18 * 0.5;
    u_xlat2.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD3.zw = u_xlat1.zw;
    vs_TEXCOORD3.xy = u_xlat2.zz + u_xlat2.xw;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD8 = in_COLOR0.x;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
UNITY_LOCATION(3) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(4) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD4;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
mediump vec3 u_xlat16_11;
vec2 u_xlat15;
float u_xlat16;
mediump float u_xlat16_26;
vec2 u_xlat28;
ivec2 u_xlati28;
bvec2 u_xlatb28;
vec2 u_xlat32;
float u_xlat36;
mediump float u_xlat16_37;
float u_xlat39;
bool u_xlatb39;
float u_xlat40;
float u_xlat41;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat0.xyz = vec3(u_xlat36) * u_xlat0.xyz;
    u_xlat36 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat3.xyz = vec3(u_xlat36) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat36) + _WorldSpaceLightPos0.xyz;
    u_xlat36 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat4.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat36 = log2(u_xlat36);
    u_xlat36 = u_xlat36 * 10.0;
    u_xlat36 = exp2(u_xlat36);
    u_xlat36 = u_xlat36 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat39 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat39 * u_xlat39;
    u_xlat39 = u_xlat39 * u_xlat4.x;
    u_xlat39 = u_xlat39 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_37 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_37 = min(u_xlat16_37, 1.0);
        u_xlat16_37 = (-u_xlat16_37) + 1.0;
        u_xlat16_26 = sqrt(u_xlat16_37);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat16 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat16;
        u_xlat16 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat40 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat5.xyz = vec3(u_xlat40) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat32.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat32.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat32.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat40 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat41 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat40 = max(u_xlat40, u_xlat41);
        u_xlat40 = max(u_xlat40, 9.99999996e-13);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat40) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_26) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat16) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat16 = u_xlat16 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat16) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat16 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat5.xy = vec2(u_xlat16) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat16) + u_xlat3.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = vec3(u_xlat16) * u_xlat6.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat41 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat41 = inversesqrt(u_xlat41);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat41) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat15.x = log2(u_xlat16);
        u_xlat15.xy = u_xlat15.xx * vec2(260.0, 40.0);
        u_xlat15.xy = exp2(u_xlat15.xy);
        u_xlat15.xy = u_xlat15.xy * vec2(0.899999976, 0.0900000036);
        u_xlat15.x = u_xlat15.y + u_xlat15.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat15.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat15.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat15.x = max(u_xlat15.x, 0.0299999993);
        u_xlat15.x = min(u_xlat15.x, 0.800000012);
        u_xlat3.x = u_xlat15.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat4.x = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat4.x = u_xlat4.x * u_xlat16 + _LightShadowData.x;
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz * u_xlat4.xxx + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = u_xlat4.xxx * _LightColor0.xyz;
    u_xlat16_11.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = u_xlat16_10.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_11.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat39) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat39 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat39);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb39 = _Fade<0.999000013;
    if(u_xlatb39){
        u_xlat28.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat28.xyxx, (-u_xlat28.xyxx)).xy;
        u_xlat28.xy = fract(u_xlat28.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat28;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat28.x : (-u_xlat28.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat28.y : (-u_xlat28.y);
            u_xlat28 = hlslcc_movcTemp;
        }
        u_xlat28.xy = u_xlat28.xy * vec2(4.0, 4.0);
        u_xlati28.xy = ivec2(u_xlat28.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati28.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati28.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati28.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = (-u_xlat39) * 0.0625 + _Fade;
        u_xlatb39 = u_xlat39<0.0;
        if(u_xlatb39){discard;}
    }
    u_xlatb39 = 1.0<_RetroColorLevels;
    if(u_xlatb39){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb28.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb28.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb28.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = u_xlat39 * 0.0625 + -0.5;
        u_xlat39 = u_xlat39 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat39);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat39 = vs_TEXCOORD4;
    u_xlat39 = clamp(u_xlat39, 0.0, 1.0);
    u_xlat3.xyz = u_xlat3.xyz + (-unity_FogColor.xyz);
    u_xlat3.xyz = vec3(u_xlat39) * u_xlat3.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "SHADOWS_SCREEN" }
"// 12307 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec3 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
vec4 u_xlat4;
mediump vec3 u_xlat16_4;
mediump vec4 u_xlat16_5;
mediump vec3 u_xlat16_6;
vec4 u_xlat7;
float u_xlat8;
float u_xlat24;
int u_xlati24;
uint u_xlatu24;
bool u_xlatb24;
float u_xlat25;
mediump float u_xlat16_28;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat8 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat8;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlatb24 = 0.0<_RetroSnap;
    if(u_xlatb24){
        u_xlati24 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 1)].xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati24].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 2)].xyz * u_xlat1.zzz + u_xlat2.xyz;
        u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 3)].xyz;
        u_xlat25 = max(abs(u_xlat2.z), 0.25);
        u_xlat25 = u_xlat25 * _RetroSnap;
        u_xlat2.xy = u_xlat2.xy / vec2(u_xlat25);
        u_xlat2.xy = roundEven(u_xlat2.xy);
        u_xlat2.xy = vec2(u_xlat25) * u_xlat2.xy;
        u_xlat3.xyz = u_xlat2.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 1)].xyz;
        u_xlat2.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati24].xyz * u_xlat2.xxx + u_xlat3.xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 2)].xyz * u_xlat2.zzz + u_xlat2.xyw;
        u_xlat1.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 3)].xyz;
    }
    u_xlati24 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati24] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 2)] * u_xlat1.zzzz + u_xlat2;
    u_xlat2 = u_xlat2 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 3)];
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat24 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat3.xyz = vec3(u_xlat24) * u_xlat3.xyz;
    u_xlatu24 = gl_ViewID_OVR;
    vs_TEXCOORD6.xyz = (-u_xlat1.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu24)].xyz;
    u_xlat24 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat1.xyz = vec3(u_xlat24) * _LightColor0.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_4.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_4.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_4.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_5 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_5);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_5);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_5);
    u_xlat16_28 = u_xlat3.y * u_xlat3.y;
    u_xlat16_28 = u_xlat3.x * u_xlat3.x + (-u_xlat16_28);
    u_xlat16_5.xyz = unity_SHC.xyz * vec3(u_xlat16_28) + u_xlat16_6.xyz;
    vs_TEXCOORD2.xyz = u_xlat16_4.xyz + u_xlat16_5.xyz;
    u_xlat7.xz = u_xlat2.xw * vec2(0.5, 0.5);
    u_xlat24 = u_xlat2.y * _ProjectionParams.x;
    u_xlat7.w = u_xlat24 * 0.5;
    vs_TEXCOORD3.xy = u_xlat7.zz + u_xlat7.xw;
    u_xlat4 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat4 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat4;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat4;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat4 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat4;
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat4;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat4;
    u_xlat0.x = u_xlat2.z * unity_FogParams.x;
    u_xlat0.x = u_xlat0.x * (-u_xlat0.x);
    vs_TEXCOORD4 = exp2(u_xlat0.x);
    gl_Position = u_xlat2;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat1.xyz;
    vs_TEXCOORD3.zw = u_xlat2.zw;
    vs_TEXCOORD7.xyz = u_xlat3.xyz;
    vs_TEXCOORD8 = in_COLOR0.x;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
UNITY_LOCATION(3) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(4) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD4;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
mediump vec3 u_xlat16_11;
vec2 u_xlat15;
float u_xlat16;
mediump float u_xlat16_26;
vec2 u_xlat28;
ivec2 u_xlati28;
bvec2 u_xlatb28;
vec2 u_xlat32;
float u_xlat36;
mediump float u_xlat16_37;
float u_xlat39;
bool u_xlatb39;
float u_xlat40;
float u_xlat41;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat0.xyz = vec3(u_xlat36) * u_xlat0.xyz;
    u_xlat36 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat3.xyz = vec3(u_xlat36) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat36) + _WorldSpaceLightPos0.xyz;
    u_xlat36 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat4.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat36 = log2(u_xlat36);
    u_xlat36 = u_xlat36 * 10.0;
    u_xlat36 = exp2(u_xlat36);
    u_xlat36 = u_xlat36 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat39 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat39 * u_xlat39;
    u_xlat39 = u_xlat39 * u_xlat4.x;
    u_xlat39 = u_xlat39 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_37 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_37 = min(u_xlat16_37, 1.0);
        u_xlat16_37 = (-u_xlat16_37) + 1.0;
        u_xlat16_26 = sqrt(u_xlat16_37);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat16 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat16;
        u_xlat16 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat40 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat5.xyz = vec3(u_xlat40) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat32.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat32.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat32.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat40 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat41 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat40 = max(u_xlat40, u_xlat41);
        u_xlat40 = max(u_xlat40, 9.99999996e-13);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat40) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_26) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat16) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat16 = u_xlat16 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat16) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat16 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat5.xy = vec2(u_xlat16) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat16) + u_xlat3.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = vec3(u_xlat16) * u_xlat6.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat41 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat41 = inversesqrt(u_xlat41);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat41) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat15.x = log2(u_xlat16);
        u_xlat15.xy = u_xlat15.xx * vec2(260.0, 40.0);
        u_xlat15.xy = exp2(u_xlat15.xy);
        u_xlat15.xy = u_xlat15.xy * vec2(0.899999976, 0.0900000036);
        u_xlat15.x = u_xlat15.y + u_xlat15.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat15.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat15.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat15.x = max(u_xlat15.x, 0.0299999993);
        u_xlat15.x = min(u_xlat15.x, 0.800000012);
        u_xlat3.x = u_xlat15.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat4.x = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat4.x = u_xlat4.x * u_xlat16 + _LightShadowData.x;
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz * u_xlat4.xxx + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = u_xlat4.xxx * _LightColor0.xyz;
    u_xlat16_11.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = u_xlat16_10.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_11.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat39) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat39 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat39);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb39 = _Fade<0.999000013;
    if(u_xlatb39){
        u_xlat28.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat28.xyxx, (-u_xlat28.xyxx)).xy;
        u_xlat28.xy = fract(u_xlat28.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat28;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat28.x : (-u_xlat28.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat28.y : (-u_xlat28.y);
            u_xlat28 = hlslcc_movcTemp;
        }
        u_xlat28.xy = u_xlat28.xy * vec2(4.0, 4.0);
        u_xlati28.xy = ivec2(u_xlat28.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati28.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati28.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati28.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = (-u_xlat39) * 0.0625 + _Fade;
        u_xlatb39 = u_xlat39<0.0;
        if(u_xlatb39){discard;}
    }
    u_xlatb39 = 1.0<_RetroColorLevels;
    if(u_xlatb39){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb28.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb28.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb28.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = u_xlat39 * 0.0625 + -0.5;
        u_xlat39 = u_xlat39 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat39);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat39 = vs_TEXCOORD4;
    u_xlat39 = clamp(u_xlat39, 0.0, 1.0);
    u_xlat3.xyz = u_xlat3.xyz + (-unity_FogColor.xyz);
    u_xlat3.xyz = vec3(u_xlat39) * u_xlat3.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
"// 12655 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "LIGHTPROBE_SH" "SHADOWS_SCREEN" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
vec3 u_xlat3;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
float u_xlat6;
float u_xlat18;
bool u_xlatb18;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat6 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat6;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat1.zzz + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat18 = max(abs(u_xlat2.z), 0.25);
    u_xlat18 = u_xlat18 * _RetroSnap;
    u_xlat2.xy = u_xlat2.xy / vec2(u_xlat18);
    u_xlat2.xy = roundEven(u_xlat2.xy);
    u_xlat2.xy = vec2(u_xlat18) * u_xlat2.xy;
    u_xlat3.xyz = u_xlat2.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat2.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat2.xxx + u_xlat3.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat2.zzz + u_xlat2.xyw;
    u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb18 = 0.0<_RetroSnap;
    u_xlat1.xyz = (bool(u_xlatb18)) ? u_xlat2.xyz : u_xlat1.xyz;
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat2;
    vs_TEXCOORD6.xyz = (-u_xlat1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat1 = u_xlat2 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    u_xlat18 = u_xlat1.z * unity_FogParams.x;
    u_xlat18 = u_xlat18 * (-u_xlat18);
    vs_TEXCOORD4 = exp2(u_xlat18);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat2.xyz = vec3(u_xlat18) * u_xlat2.xyz;
    u_xlat18 = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat18 = clamp(u_xlat18, 0.0, 1.0);
    u_xlat3.xyz = vec3(u_xlat18) * _LightColor0.xyz;
    vs_TEXCOORD1.xyz = u_xlat3.xyz;
    u_xlat16_4.x = u_xlat2.y * u_xlat2.y;
    u_xlat16_4.x = u_xlat2.x * u_xlat2.x + (-u_xlat16_4.x);
    u_xlat16_3 = u_xlat2.yzzx * u_xlat2.xyzz;
    u_xlat16_5.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_5.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_5.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_4.xyz = unity_SHC.xyz * u_xlat16_4.xxx + u_xlat16_5.xyz;
    u_xlat2.w = 1.0;
    u_xlat16_5.x = dot(unity_SHAr, u_xlat2);
    u_xlat16_5.y = dot(unity_SHAg, u_xlat2);
    u_xlat16_5.z = dot(unity_SHAb, u_xlat2);
    vs_TEXCOORD7.xyz = u_xlat2.xyz;
    vs_TEXCOORD2.xyz = u_xlat16_4.xyz + u_xlat16_5.xyz;
    u_xlat18 = u_xlat1.y * _ProjectionParams.x;
    u_xlat2.w = u_xlat18 * 0.5;
    u_xlat2.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD3.zw = u_xlat1.zw;
    vs_TEXCOORD3.xy = u_xlat2.zz + u_xlat2.xw;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD8 = in_COLOR0.x;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
UNITY_LOCATION(3) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(4) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD4;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
mediump vec3 u_xlat16_11;
vec2 u_xlat15;
float u_xlat16;
mediump float u_xlat16_26;
vec2 u_xlat28;
ivec2 u_xlati28;
bvec2 u_xlatb28;
vec2 u_xlat32;
float u_xlat36;
mediump float u_xlat16_37;
float u_xlat39;
bool u_xlatb39;
float u_xlat40;
float u_xlat41;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat0.xyz = vec3(u_xlat36) * u_xlat0.xyz;
    u_xlat36 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat3.xyz = vec3(u_xlat36) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat36) + _WorldSpaceLightPos0.xyz;
    u_xlat36 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat4.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat36 = log2(u_xlat36);
    u_xlat36 = u_xlat36 * 10.0;
    u_xlat36 = exp2(u_xlat36);
    u_xlat36 = u_xlat36 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat39 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat39 * u_xlat39;
    u_xlat39 = u_xlat39 * u_xlat4.x;
    u_xlat39 = u_xlat39 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_37 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_37 = min(u_xlat16_37, 1.0);
        u_xlat16_37 = (-u_xlat16_37) + 1.0;
        u_xlat16_26 = sqrt(u_xlat16_37);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat16 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat16;
        u_xlat16 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat40 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat5.xyz = vec3(u_xlat40) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat32.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat32.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat32.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat40 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat41 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat40 = max(u_xlat40, u_xlat41);
        u_xlat40 = max(u_xlat40, 9.99999996e-13);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat40) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_26) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat16) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat16 = u_xlat16 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat16) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat16 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat5.xy = vec2(u_xlat16) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat16) + u_xlat3.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = vec3(u_xlat16) * u_xlat6.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat41 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat41 = inversesqrt(u_xlat41);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat41) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat15.x = log2(u_xlat16);
        u_xlat15.xy = u_xlat15.xx * vec2(260.0, 40.0);
        u_xlat15.xy = exp2(u_xlat15.xy);
        u_xlat15.xy = u_xlat15.xy * vec2(0.899999976, 0.0900000036);
        u_xlat15.x = u_xlat15.y + u_xlat15.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat15.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat15.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat15.x = max(u_xlat15.x, 0.0299999993);
        u_xlat15.x = min(u_xlat15.x, 0.800000012);
        u_xlat3.x = u_xlat15.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat4.x = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat4.x = u_xlat4.x * u_xlat16 + _LightShadowData.x;
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz * u_xlat4.xxx + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = u_xlat4.xxx * _LightColor0.xyz;
    u_xlat16_11.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = u_xlat16_10.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_11.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat39) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat39 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat39);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb39 = _Fade<0.999000013;
    if(u_xlatb39){
        u_xlat28.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat28.xyxx, (-u_xlat28.xyxx)).xy;
        u_xlat28.xy = fract(u_xlat28.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat28;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat28.x : (-u_xlat28.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat28.y : (-u_xlat28.y);
            u_xlat28 = hlslcc_movcTemp;
        }
        u_xlat28.xy = u_xlat28.xy * vec2(4.0, 4.0);
        u_xlati28.xy = ivec2(u_xlat28.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati28.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati28.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati28.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = (-u_xlat39) * 0.0625 + _Fade;
        u_xlatb39 = u_xlat39<0.0;
        if(u_xlatb39){discard;}
    }
    u_xlatb39 = 1.0<_RetroColorLevels;
    if(u_xlatb39){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb28.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb28.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb28.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = u_xlat39 * 0.0625 + -0.5;
        u_xlat39 = u_xlat39 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat39);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat39 = vs_TEXCOORD4;
    u_xlat39 = clamp(u_xlat39, 0.0, 1.0);
    u_xlat3.xyz = u_xlat3.xyz + (-unity_FogColor.xyz);
    u_xlat3.xyz = vec3(u_xlat39) * u_xlat3.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "LIGHTPROBE_SH" "SHADOWS_SCREEN" }
"// 12307 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec3 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
vec4 u_xlat4;
mediump vec3 u_xlat16_4;
mediump vec4 u_xlat16_5;
mediump vec3 u_xlat16_6;
vec4 u_xlat7;
float u_xlat8;
float u_xlat24;
int u_xlati24;
uint u_xlatu24;
bool u_xlatb24;
float u_xlat25;
mediump float u_xlat16_28;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat8 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat8;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlatb24 = 0.0<_RetroSnap;
    if(u_xlatb24){
        u_xlati24 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 1)].xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati24].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 2)].xyz * u_xlat1.zzz + u_xlat2.xyz;
        u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 3)].xyz;
        u_xlat25 = max(abs(u_xlat2.z), 0.25);
        u_xlat25 = u_xlat25 * _RetroSnap;
        u_xlat2.xy = u_xlat2.xy / vec2(u_xlat25);
        u_xlat2.xy = roundEven(u_xlat2.xy);
        u_xlat2.xy = vec2(u_xlat25) * u_xlat2.xy;
        u_xlat3.xyz = u_xlat2.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 1)].xyz;
        u_xlat2.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati24].xyz * u_xlat2.xxx + u_xlat3.xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 2)].xyz * u_xlat2.zzz + u_xlat2.xyw;
        u_xlat1.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 3)].xyz;
    }
    u_xlati24 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati24] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 2)] * u_xlat1.zzzz + u_xlat2;
    u_xlat2 = u_xlat2 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 3)];
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat24 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat3.xyz = vec3(u_xlat24) * u_xlat3.xyz;
    u_xlatu24 = gl_ViewID_OVR;
    vs_TEXCOORD6.xyz = (-u_xlat1.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu24)].xyz;
    u_xlat24 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat1.xyz = vec3(u_xlat24) * _LightColor0.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_4.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_4.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_4.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_5 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_5);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_5);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_5);
    u_xlat16_28 = u_xlat3.y * u_xlat3.y;
    u_xlat16_28 = u_xlat3.x * u_xlat3.x + (-u_xlat16_28);
    u_xlat16_5.xyz = unity_SHC.xyz * vec3(u_xlat16_28) + u_xlat16_6.xyz;
    vs_TEXCOORD2.xyz = u_xlat16_4.xyz + u_xlat16_5.xyz;
    u_xlat7.xz = u_xlat2.xw * vec2(0.5, 0.5);
    u_xlat24 = u_xlat2.y * _ProjectionParams.x;
    u_xlat7.w = u_xlat24 * 0.5;
    vs_TEXCOORD3.xy = u_xlat7.zz + u_xlat7.xw;
    u_xlat4 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat4 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat4;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat4;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat4 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat4;
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat4;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat4;
    u_xlat0.x = u_xlat2.z * unity_FogParams.x;
    u_xlat0.x = u_xlat0.x * (-u_xlat0.x);
    vs_TEXCOORD4 = exp2(u_xlat0.x);
    gl_Position = u_xlat2;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat1.xyz;
    vs_TEXCOORD3.zw = u_xlat2.zw;
    vs_TEXCOORD7.xyz = u_xlat3.xyz;
    vs_TEXCOORD8 = in_COLOR0.x;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
UNITY_LOCATION(3) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(4) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD4;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
mediump vec3 u_xlat16_11;
vec2 u_xlat15;
float u_xlat16;
mediump float u_xlat16_26;
vec2 u_xlat28;
ivec2 u_xlati28;
bvec2 u_xlatb28;
vec2 u_xlat32;
float u_xlat36;
mediump float u_xlat16_37;
float u_xlat39;
bool u_xlatb39;
float u_xlat40;
float u_xlat41;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat0.xyz = vec3(u_xlat36) * u_xlat0.xyz;
    u_xlat36 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat3.xyz = vec3(u_xlat36) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat36) + _WorldSpaceLightPos0.xyz;
    u_xlat36 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat4.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat36 = log2(u_xlat36);
    u_xlat36 = u_xlat36 * 10.0;
    u_xlat36 = exp2(u_xlat36);
    u_xlat36 = u_xlat36 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat39 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat39 * u_xlat39;
    u_xlat39 = u_xlat39 * u_xlat4.x;
    u_xlat39 = u_xlat39 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_37 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_37 = min(u_xlat16_37, 1.0);
        u_xlat16_37 = (-u_xlat16_37) + 1.0;
        u_xlat16_26 = sqrt(u_xlat16_37);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat16 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat16;
        u_xlat16 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat40 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat5.xyz = vec3(u_xlat40) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat32.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat32.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat32.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat40 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat41 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat40 = max(u_xlat40, u_xlat41);
        u_xlat40 = max(u_xlat40, 9.99999996e-13);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat40) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_26) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat16) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat16 = u_xlat16 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat16) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat16 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat5.xy = vec2(u_xlat16) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat16) + u_xlat3.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = vec3(u_xlat16) * u_xlat6.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat41 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat41 = inversesqrt(u_xlat41);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat41) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat15.x = log2(u_xlat16);
        u_xlat15.xy = u_xlat15.xx * vec2(260.0, 40.0);
        u_xlat15.xy = exp2(u_xlat15.xy);
        u_xlat15.xy = u_xlat15.xy * vec2(0.899999976, 0.0900000036);
        u_xlat15.x = u_xlat15.y + u_xlat15.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat15.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat15.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat15.x = max(u_xlat15.x, 0.0299999993);
        u_xlat15.x = min(u_xlat15.x, 0.800000012);
        u_xlat3.x = u_xlat15.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat4.x = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat4.x = u_xlat4.x * u_xlat16 + _LightShadowData.x;
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz * u_xlat4.xxx + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = u_xlat4.xxx * _LightColor0.xyz;
    u_xlat16_11.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = u_xlat16_10.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_11.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat39) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat39 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat39);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb39 = _Fade<0.999000013;
    if(u_xlatb39){
        u_xlat28.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat28.xyxx, (-u_xlat28.xyxx)).xy;
        u_xlat28.xy = fract(u_xlat28.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat28;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat28.x : (-u_xlat28.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat28.y : (-u_xlat28.y);
            u_xlat28 = hlslcc_movcTemp;
        }
        u_xlat28.xy = u_xlat28.xy * vec2(4.0, 4.0);
        u_xlati28.xy = ivec2(u_xlat28.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati28.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati28.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati28.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = (-u_xlat39) * 0.0625 + _Fade;
        u_xlatb39 = u_xlat39<0.0;
        if(u_xlatb39){discard;}
    }
    u_xlatb39 = 1.0<_RetroColorLevels;
    if(u_xlatb39){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb28.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb28.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb28.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = u_xlat39 * 0.0625 + -0.5;
        u_xlat39 = u_xlat39 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat39);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat39 = vs_TEXCOORD4;
    u_xlat39 = clamp(u_xlat39, 0.0, 1.0);
    u_xlat3.xyz = u_xlat3.xyz + (-unity_FogColor.xyz);
    u_xlat3.xyz = vec3(u_xlat39) * u_xlat3.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
"// 12655 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "VERTEXLIGHT_ON" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
mediump vec3 u_xlat16_5;
vec4 u_xlat6;
float u_xlat7;
float u_xlat21;
bool u_xlatb21;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat7 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat7;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyw = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat0.xyw;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat21 = max(abs(u_xlat1.z), 0.25);
    u_xlat21 = u_xlat21 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat21);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat21) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb21)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    u_xlat21 = u_xlat1.z * unity_FogParams.x;
    u_xlat21 = u_xlat21 * (-u_xlat21);
    vs_TEXCOORD4 = exp2(u_xlat21);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat21 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat21 = inversesqrt(u_xlat21);
    u_xlat2.xyz = vec3(u_xlat21) * u_xlat2.xyz;
    u_xlat21 = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat3.xyz = vec3(u_xlat21) * _LightColor0.xyz;
    vs_TEXCOORD1.xyz = u_xlat3.xyz;
    u_xlat16_4.x = u_xlat2.y * u_xlat2.y;
    u_xlat16_4.x = u_xlat2.x * u_xlat2.x + (-u_xlat16_4.x);
    u_xlat16_3 = u_xlat2.yzzx * u_xlat2.xyzz;
    u_xlat16_5.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_5.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_5.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_4.xyz = unity_SHC.xyz * u_xlat16_4.xxx + u_xlat16_5.xyz;
    u_xlat2.w = 1.0;
    u_xlat16_5.x = dot(unity_SHAr, u_xlat2);
    u_xlat16_5.y = dot(unity_SHAg, u_xlat2);
    u_xlat16_5.z = dot(unity_SHAb, u_xlat2);
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_5.xyz;
    u_xlat3 = (-u_xlat0.xxxx) + unity_4LightPosX0;
    u_xlat5 = (-u_xlat0.yyyy) + unity_4LightPosY0;
    u_xlat6 = u_xlat2.yyyy * u_xlat5;
    u_xlat5 = u_xlat5 * u_xlat5;
    u_xlat5 = u_xlat3 * u_xlat3 + u_xlat5;
    u_xlat3 = u_xlat3 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = (-u_xlat0.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD6.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat0 = u_xlat6 * u_xlat2.zzzz + u_xlat3;
    u_xlat3 = u_xlat6 * u_xlat6 + u_xlat5;
    u_xlat3 = max(u_xlat3, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    vs_TEXCOORD7.xyz = u_xlat2.xyz;
    u_xlat2 = inversesqrt(u_xlat3);
    u_xlat3 = u_xlat3 * unity_4LightAtten0 + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = vec4(1.0, 1.0, 1.0, 1.0) / u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat2;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat3 * u_xlat0;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = u_xlat0.xyz + u_xlat16_4.xyz;
    vs_TEXCOORD2.xyz = u_xlat0.xyz;
    u_xlat0.x = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat0.x * 0.5;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD3.zw = u_xlat1.zw;
    vs_TEXCOORD3.xy = u_xlat0.zz + u_xlat0.xw;
    vs_TEXCOORD8 = in_COLOR0.x;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD4;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
vec2 u_xlat14;
float u_xlat15;
mediump float u_xlat16_24;
vec2 u_xlat26;
ivec2 u_xlati26;
bvec2 u_xlatb26;
vec2 u_xlat30;
float u_xlat33;
mediump float u_xlat16_34;
float u_xlat36;
bool u_xlatb36;
float u_xlat37;
float u_xlat38;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat0.xyz = vec3(u_xlat33) * u_xlat0.xyz;
    u_xlat33 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat3.xyz = vec3(u_xlat33) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat33) + _WorldSpaceLightPos0.xyz;
    u_xlat33 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat4.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat33 = clamp(u_xlat33, 0.0, 1.0);
    u_xlat33 = log2(u_xlat33);
    u_xlat33 = u_xlat33 * 10.0;
    u_xlat33 = exp2(u_xlat33);
    u_xlat33 = u_xlat33 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat36 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat36 * u_xlat36;
    u_xlat36 = u_xlat36 * u_xlat4.x;
    u_xlat36 = u_xlat36 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_34 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_34 = min(u_xlat16_34, 1.0);
        u_xlat16_34 = (-u_xlat16_34) + 1.0;
        u_xlat16_24 = sqrt(u_xlat16_34);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat15 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat15;
        u_xlat15 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat37 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat5.xyz = vec3(u_xlat37) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat30.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat30.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat30.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat37 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat38 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat37 = max(u_xlat37, u_xlat38);
        u_xlat37 = max(u_xlat37, 9.99999996e-13);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat37) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_24) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat15) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat15 = u_xlat15 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat15) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat15 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat5.xy = vec2(u_xlat15) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat15) + u_xlat3.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = vec3(u_xlat15) * u_xlat6.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat38 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat38 = inversesqrt(u_xlat38);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat38) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat14.x = log2(u_xlat15);
        u_xlat14.xy = u_xlat14.xx * vec2(260.0, 40.0);
        u_xlat14.xy = exp2(u_xlat14.xy);
        u_xlat14.xy = u_xlat14.xy * vec2(0.899999976, 0.0900000036);
        u_xlat14.x = u_xlat14.y + u_xlat14.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat14.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat14.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat14.x = max(u_xlat14.x, 0.0299999993);
        u_xlat14.x = min(u_xlat14.x, 0.800000012);
        u_xlat3.x = u_xlat14.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = _LightColor0.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_10.xyz;
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat36 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat36);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb36 = _Fade<0.999000013;
    if(u_xlatb36){
        u_xlat26.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat26.xyxx, (-u_xlat26.xyxx)).xy;
        u_xlat26.xy = fract(u_xlat26.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat26;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat26.x : (-u_xlat26.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat26.y : (-u_xlat26.y);
            u_xlat26 = hlslcc_movcTemp;
        }
        u_xlat26.xy = u_xlat26.xy * vec2(4.0, 4.0);
        u_xlati26.xy = ivec2(u_xlat26.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati26.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati26.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati26.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = (-u_xlat36) * 0.0625 + _Fade;
        u_xlatb36 = u_xlat36<0.0;
        if(u_xlatb36){discard;}
    }
    u_xlatb36 = 1.0<_RetroColorLevels;
    if(u_xlatb36){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb26.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb26.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb26.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = u_xlat36 * 0.0625 + -0.5;
        u_xlat36 = u_xlat36 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat36);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat36 = vs_TEXCOORD4;
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat3.xyz = u_xlat3.xyz + (-unity_FogColor.xyz);
    u_xlat3.xyz = vec3(u_xlat36) * u_xlat3.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "VERTEXLIGHT_ON" }
"// 12631 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
vec3 u_xlat3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
mediump vec4 u_xlat16_5;
vec4 u_xlat6;
mediump vec3 u_xlat16_6;
vec4 u_xlat7;
float u_xlat8;
float u_xlat24;
int u_xlati24;
uint u_xlatu24;
bool u_xlatb24;
float u_xlat25;
mediump float u_xlat16_28;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat8 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat8;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyw = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat0.xyw;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb24 = 0.0<_RetroSnap;
    if(u_xlatb24){
        u_xlati24 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati24].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 3)].xyz;
        u_xlat25 = max(abs(u_xlat1.z), 0.25);
        u_xlat25 = u_xlat25 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat25);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat25) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati24].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 3)].xyz;
    }
    u_xlati24 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati24] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 3)];
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat24 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat2.xyz = vec3(u_xlat24) * u_xlat2.xyz;
    u_xlatu24 = gl_ViewID_OVR;
    vs_TEXCOORD6.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu24)].xyz;
    u_xlat24 = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat3.xyz = vec3(u_xlat24) * _LightColor0.xyz;
    u_xlat2.w = 1.0;
    u_xlat16_4.x = dot(unity_SHAr, u_xlat2);
    u_xlat16_4.y = dot(unity_SHAg, u_xlat2);
    u_xlat16_4.z = dot(unity_SHAb, u_xlat2);
    u_xlat16_5 = u_xlat2.yzzx * u_xlat2.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_5);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_5);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_5);
    u_xlat16_28 = u_xlat2.y * u_xlat2.y;
    u_xlat16_28 = u_xlat2.x * u_xlat2.x + (-u_xlat16_28);
    u_xlat16_5.xyz = unity_SHC.xyz * vec3(u_xlat16_28) + u_xlat16_6.xyz;
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_5.xyz;
    u_xlat5 = (-u_xlat0.xxxx) + unity_4LightPosX0;
    u_xlat6 = (-u_xlat0.yyyy) + unity_4LightPosY0;
    u_xlat0 = (-u_xlat0.zzzz) + unity_4LightPosZ0;
    u_xlat7 = u_xlat6 * u_xlat6;
    u_xlat7 = u_xlat5 * u_xlat5 + u_xlat7;
    u_xlat7 = u_xlat0 * u_xlat0 + u_xlat7;
    u_xlat7 = max(u_xlat7, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * u_xlat6;
    u_xlat5 = u_xlat5 * u_xlat2.xxxx + u_xlat6;
    u_xlat0 = u_xlat0 * u_xlat2.zzzz + u_xlat5;
    u_xlat5 = inversesqrt(u_xlat7);
    u_xlat0 = u_xlat0 * u_xlat5;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat5 = u_xlat7 * unity_4LightAtten0 + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = vec4(1.0, 1.0, 1.0, 1.0) / u_xlat5;
    u_xlat0 = u_xlat0 * u_xlat5;
    u_xlat7.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat7.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat7.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat7.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = u_xlat0.xyz + u_xlat16_4.xyz;
    u_xlat7.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat24 = u_xlat1.y * _ProjectionParams.x;
    u_xlat7.w = u_xlat24 * 0.5;
    vs_TEXCOORD3.xy = u_xlat7.zz + u_xlat7.xw;
    u_xlat24 = u_xlat1.z * unity_FogParams.x;
    u_xlat24 = u_xlat24 * (-u_xlat24);
    vs_TEXCOORD4 = exp2(u_xlat24);
    gl_Position = u_xlat1;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat3.xyz;
    vs_TEXCOORD2.xyz = u_xlat0.xyz;
    vs_TEXCOORD3.zw = u_xlat1.zw;
    vs_TEXCOORD7.xyz = u_xlat2.xyz;
    vs_TEXCOORD8 = in_COLOR0.x;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD4;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
vec2 u_xlat14;
float u_xlat15;
mediump float u_xlat16_24;
vec2 u_xlat26;
ivec2 u_xlati26;
bvec2 u_xlatb26;
vec2 u_xlat30;
float u_xlat33;
mediump float u_xlat16_34;
float u_xlat36;
bool u_xlatb36;
float u_xlat37;
float u_xlat38;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat0.xyz = vec3(u_xlat33) * u_xlat0.xyz;
    u_xlat33 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat3.xyz = vec3(u_xlat33) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat33) + _WorldSpaceLightPos0.xyz;
    u_xlat33 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat4.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat33 = clamp(u_xlat33, 0.0, 1.0);
    u_xlat33 = log2(u_xlat33);
    u_xlat33 = u_xlat33 * 10.0;
    u_xlat33 = exp2(u_xlat33);
    u_xlat33 = u_xlat33 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat36 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat36 * u_xlat36;
    u_xlat36 = u_xlat36 * u_xlat4.x;
    u_xlat36 = u_xlat36 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_34 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_34 = min(u_xlat16_34, 1.0);
        u_xlat16_34 = (-u_xlat16_34) + 1.0;
        u_xlat16_24 = sqrt(u_xlat16_34);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat15 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat15;
        u_xlat15 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat37 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat5.xyz = vec3(u_xlat37) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat30.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat30.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat30.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat37 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat38 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat37 = max(u_xlat37, u_xlat38);
        u_xlat37 = max(u_xlat37, 9.99999996e-13);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat37) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_24) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat15) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat15 = u_xlat15 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat15) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat15 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat5.xy = vec2(u_xlat15) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat15) + u_xlat3.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = vec3(u_xlat15) * u_xlat6.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat38 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat38 = inversesqrt(u_xlat38);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat38) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat14.x = log2(u_xlat15);
        u_xlat14.xy = u_xlat14.xx * vec2(260.0, 40.0);
        u_xlat14.xy = exp2(u_xlat14.xy);
        u_xlat14.xy = u_xlat14.xy * vec2(0.899999976, 0.0900000036);
        u_xlat14.x = u_xlat14.y + u_xlat14.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat14.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat14.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat14.x = max(u_xlat14.x, 0.0299999993);
        u_xlat14.x = min(u_xlat14.x, 0.800000012);
        u_xlat3.x = u_xlat14.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = _LightColor0.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_10.xyz;
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat36 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat36);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb36 = _Fade<0.999000013;
    if(u_xlatb36){
        u_xlat26.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat26.xyxx, (-u_xlat26.xyxx)).xy;
        u_xlat26.xy = fract(u_xlat26.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat26;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat26.x : (-u_xlat26.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat26.y : (-u_xlat26.y);
            u_xlat26 = hlslcc_movcTemp;
        }
        u_xlat26.xy = u_xlat26.xy * vec2(4.0, 4.0);
        u_xlati26.xy = ivec2(u_xlat26.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati26.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati26.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati26.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = (-u_xlat36) * 0.0625 + _Fade;
        u_xlatb36 = u_xlat36<0.0;
        if(u_xlatb36){discard;}
    }
    u_xlatb36 = 1.0<_RetroColorLevels;
    if(u_xlatb36){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb26.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb26.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb26.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = u_xlat36 * 0.0625 + -0.5;
        u_xlat36 = u_xlat36 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat36);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat36 = vs_TEXCOORD4;
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat3.xyz = u_xlat3.xyz + (-unity_FogColor.xyz);
    u_xlat3.xyz = vec3(u_xlat36) * u_xlat3.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
"// 12947 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "VERTEXLIGHT_ON" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
mediump vec3 u_xlat16_5;
vec4 u_xlat6;
float u_xlat7;
float u_xlat21;
bool u_xlatb21;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat7 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat7;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyw = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat0.xyw;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat21 = max(abs(u_xlat1.z), 0.25);
    u_xlat21 = u_xlat21 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat21);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat21) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb21)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    u_xlat21 = u_xlat1.z * unity_FogParams.x;
    u_xlat21 = u_xlat21 * (-u_xlat21);
    vs_TEXCOORD4 = exp2(u_xlat21);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat21 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat21 = inversesqrt(u_xlat21);
    u_xlat2.xyz = vec3(u_xlat21) * u_xlat2.xyz;
    u_xlat21 = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat3.xyz = vec3(u_xlat21) * _LightColor0.xyz;
    vs_TEXCOORD1.xyz = u_xlat3.xyz;
    u_xlat16_4.x = u_xlat2.y * u_xlat2.y;
    u_xlat16_4.x = u_xlat2.x * u_xlat2.x + (-u_xlat16_4.x);
    u_xlat16_3 = u_xlat2.yzzx * u_xlat2.xyzz;
    u_xlat16_5.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_5.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_5.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_4.xyz = unity_SHC.xyz * u_xlat16_4.xxx + u_xlat16_5.xyz;
    u_xlat2.w = 1.0;
    u_xlat16_5.x = dot(unity_SHAr, u_xlat2);
    u_xlat16_5.y = dot(unity_SHAg, u_xlat2);
    u_xlat16_5.z = dot(unity_SHAb, u_xlat2);
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_5.xyz;
    u_xlat3 = (-u_xlat0.xxxx) + unity_4LightPosX0;
    u_xlat5 = (-u_xlat0.yyyy) + unity_4LightPosY0;
    u_xlat6 = u_xlat2.yyyy * u_xlat5;
    u_xlat5 = u_xlat5 * u_xlat5;
    u_xlat5 = u_xlat3 * u_xlat3 + u_xlat5;
    u_xlat3 = u_xlat3 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = (-u_xlat0.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD6.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat0 = u_xlat6 * u_xlat2.zzzz + u_xlat3;
    u_xlat3 = u_xlat6 * u_xlat6 + u_xlat5;
    u_xlat3 = max(u_xlat3, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    vs_TEXCOORD7.xyz = u_xlat2.xyz;
    u_xlat2 = inversesqrt(u_xlat3);
    u_xlat3 = u_xlat3 * unity_4LightAtten0 + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = vec4(1.0, 1.0, 1.0, 1.0) / u_xlat3;
    u_xlat0 = u_xlat0 * u_xlat2;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat3 * u_xlat0;
    u_xlat2.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = u_xlat0.xyz + u_xlat16_4.xyz;
    vs_TEXCOORD2.xyz = u_xlat0.xyz;
    u_xlat0.x = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat0.x * 0.5;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD3.zw = u_xlat1.zw;
    vs_TEXCOORD3.xy = u_xlat0.zz + u_xlat0.xw;
    vs_TEXCOORD8 = in_COLOR0.x;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD4;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
vec2 u_xlat14;
float u_xlat15;
mediump float u_xlat16_24;
vec2 u_xlat26;
ivec2 u_xlati26;
bvec2 u_xlatb26;
vec2 u_xlat30;
float u_xlat33;
mediump float u_xlat16_34;
float u_xlat36;
bool u_xlatb36;
float u_xlat37;
float u_xlat38;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat0.xyz = vec3(u_xlat33) * u_xlat0.xyz;
    u_xlat33 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat3.xyz = vec3(u_xlat33) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat33) + _WorldSpaceLightPos0.xyz;
    u_xlat33 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat4.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat33 = clamp(u_xlat33, 0.0, 1.0);
    u_xlat33 = log2(u_xlat33);
    u_xlat33 = u_xlat33 * 10.0;
    u_xlat33 = exp2(u_xlat33);
    u_xlat33 = u_xlat33 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat36 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat36 * u_xlat36;
    u_xlat36 = u_xlat36 * u_xlat4.x;
    u_xlat36 = u_xlat36 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_34 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_34 = min(u_xlat16_34, 1.0);
        u_xlat16_34 = (-u_xlat16_34) + 1.0;
        u_xlat16_24 = sqrt(u_xlat16_34);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat15 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat15;
        u_xlat15 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat37 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat5.xyz = vec3(u_xlat37) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat30.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat30.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat30.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat37 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat38 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat37 = max(u_xlat37, u_xlat38);
        u_xlat37 = max(u_xlat37, 9.99999996e-13);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat37) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_24) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat15) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat15 = u_xlat15 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat15) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat15 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat5.xy = vec2(u_xlat15) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat15) + u_xlat3.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = vec3(u_xlat15) * u_xlat6.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat38 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat38 = inversesqrt(u_xlat38);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat38) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat14.x = log2(u_xlat15);
        u_xlat14.xy = u_xlat14.xx * vec2(260.0, 40.0);
        u_xlat14.xy = exp2(u_xlat14.xy);
        u_xlat14.xy = u_xlat14.xy * vec2(0.899999976, 0.0900000036);
        u_xlat14.x = u_xlat14.y + u_xlat14.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat14.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat14.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat14.x = max(u_xlat14.x, 0.0299999993);
        u_xlat14.x = min(u_xlat14.x, 0.800000012);
        u_xlat3.x = u_xlat14.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = _LightColor0.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_10.xyz;
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat36 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat36);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb36 = _Fade<0.999000013;
    if(u_xlatb36){
        u_xlat26.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat26.xyxx, (-u_xlat26.xyxx)).xy;
        u_xlat26.xy = fract(u_xlat26.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat26;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat26.x : (-u_xlat26.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat26.y : (-u_xlat26.y);
            u_xlat26 = hlslcc_movcTemp;
        }
        u_xlat26.xy = u_xlat26.xy * vec2(4.0, 4.0);
        u_xlati26.xy = ivec2(u_xlat26.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati26.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati26.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati26.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = (-u_xlat36) * 0.0625 + _Fade;
        u_xlatb36 = u_xlat36<0.0;
        if(u_xlatb36){discard;}
    }
    u_xlatb36 = 1.0<_RetroColorLevels;
    if(u_xlatb36){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb26.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb26.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb26.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = u_xlat36 * 0.0625 + -0.5;
        u_xlat36 = u_xlat36 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat36);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat36 = vs_TEXCOORD4;
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat3.xyz = u_xlat3.xyz + (-unity_FogColor.xyz);
    u_xlat3.xyz = vec3(u_xlat36) * u_xlat3.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "VERTEXLIGHT_ON" }
"// 12631 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
vec3 u_xlat3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
mediump vec4 u_xlat16_5;
vec4 u_xlat6;
mediump vec3 u_xlat16_6;
vec4 u_xlat7;
float u_xlat8;
float u_xlat24;
int u_xlati24;
uint u_xlatu24;
bool u_xlatb24;
float u_xlat25;
mediump float u_xlat16_28;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat8 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat8;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyw = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat0.xyw;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb24 = 0.0<_RetroSnap;
    if(u_xlatb24){
        u_xlati24 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati24].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati24 + 3)].xyz;
        u_xlat25 = max(abs(u_xlat1.z), 0.25);
        u_xlat25 = u_xlat25 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat25);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat25) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati24].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati24 + 3)].xyz;
    }
    u_xlati24 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati24] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 3)];
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat24 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat2.xyz = vec3(u_xlat24) * u_xlat2.xyz;
    u_xlatu24 = gl_ViewID_OVR;
    vs_TEXCOORD6.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu24)].xyz;
    u_xlat24 = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat3.xyz = vec3(u_xlat24) * _LightColor0.xyz;
    u_xlat2.w = 1.0;
    u_xlat16_4.x = dot(unity_SHAr, u_xlat2);
    u_xlat16_4.y = dot(unity_SHAg, u_xlat2);
    u_xlat16_4.z = dot(unity_SHAb, u_xlat2);
    u_xlat16_5 = u_xlat2.yzzx * u_xlat2.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_5);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_5);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_5);
    u_xlat16_28 = u_xlat2.y * u_xlat2.y;
    u_xlat16_28 = u_xlat2.x * u_xlat2.x + (-u_xlat16_28);
    u_xlat16_5.xyz = unity_SHC.xyz * vec3(u_xlat16_28) + u_xlat16_6.xyz;
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_5.xyz;
    u_xlat5 = (-u_xlat0.xxxx) + unity_4LightPosX0;
    u_xlat6 = (-u_xlat0.yyyy) + unity_4LightPosY0;
    u_xlat0 = (-u_xlat0.zzzz) + unity_4LightPosZ0;
    u_xlat7 = u_xlat6 * u_xlat6;
    u_xlat7 = u_xlat5 * u_xlat5 + u_xlat7;
    u_xlat7 = u_xlat0 * u_xlat0 + u_xlat7;
    u_xlat7 = max(u_xlat7, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * u_xlat6;
    u_xlat5 = u_xlat5 * u_xlat2.xxxx + u_xlat6;
    u_xlat0 = u_xlat0 * u_xlat2.zzzz + u_xlat5;
    u_xlat5 = inversesqrt(u_xlat7);
    u_xlat0 = u_xlat0 * u_xlat5;
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat5 = u_xlat7 * unity_4LightAtten0 + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = vec4(1.0, 1.0, 1.0, 1.0) / u_xlat5;
    u_xlat0 = u_xlat0 * u_xlat5;
    u_xlat7.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat7.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat7.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat7.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat0.xyz = u_xlat0.xyz + u_xlat16_4.xyz;
    u_xlat7.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat24 = u_xlat1.y * _ProjectionParams.x;
    u_xlat7.w = u_xlat24 * 0.5;
    vs_TEXCOORD3.xy = u_xlat7.zz + u_xlat7.xw;
    u_xlat24 = u_xlat1.z * unity_FogParams.x;
    u_xlat24 = u_xlat24 * (-u_xlat24);
    vs_TEXCOORD4 = exp2(u_xlat24);
    gl_Position = u_xlat1;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat3.xyz;
    vs_TEXCOORD2.xyz = u_xlat0.xyz;
    vs_TEXCOORD3.zw = u_xlat1.zw;
    vs_TEXCOORD7.xyz = u_xlat2.xyz;
    vs_TEXCOORD8 = in_COLOR0.x;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD4;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
vec2 u_xlat14;
float u_xlat15;
mediump float u_xlat16_24;
vec2 u_xlat26;
ivec2 u_xlati26;
bvec2 u_xlatb26;
vec2 u_xlat30;
float u_xlat33;
mediump float u_xlat16_34;
float u_xlat36;
bool u_xlatb36;
float u_xlat37;
float u_xlat38;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat0.xyz = vec3(u_xlat33) * u_xlat0.xyz;
    u_xlat33 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat3.xyz = vec3(u_xlat33) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat33) + _WorldSpaceLightPos0.xyz;
    u_xlat33 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat4.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat33 = clamp(u_xlat33, 0.0, 1.0);
    u_xlat33 = log2(u_xlat33);
    u_xlat33 = u_xlat33 * 10.0;
    u_xlat33 = exp2(u_xlat33);
    u_xlat33 = u_xlat33 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat36 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat36 * u_xlat36;
    u_xlat36 = u_xlat36 * u_xlat4.x;
    u_xlat36 = u_xlat36 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_34 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_34 = min(u_xlat16_34, 1.0);
        u_xlat16_34 = (-u_xlat16_34) + 1.0;
        u_xlat16_24 = sqrt(u_xlat16_34);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat15 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat15;
        u_xlat15 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat37 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat5.xyz = vec3(u_xlat37) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat30.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat30.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat30.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat37 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat38 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat37 = max(u_xlat37, u_xlat38);
        u_xlat37 = max(u_xlat37, 9.99999996e-13);
        u_xlat37 = inversesqrt(u_xlat37);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat37) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_24) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat15) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat15 = u_xlat15 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat15) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat15 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat5.xy = vec2(u_xlat15) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat15) + u_xlat3.xyz;
        u_xlat15 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat15 = inversesqrt(u_xlat15);
        u_xlat6.xyz = vec3(u_xlat15) * u_xlat6.xyz;
        u_xlat15 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat15 = clamp(u_xlat15, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat38 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat38 = inversesqrt(u_xlat38);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat38) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat14.x = log2(u_xlat15);
        u_xlat14.xy = u_xlat14.xx * vec2(260.0, 40.0);
        u_xlat14.xy = exp2(u_xlat14.xy);
        u_xlat14.xy = u_xlat14.xy * vec2(0.899999976, 0.0900000036);
        u_xlat14.x = u_xlat14.y + u_xlat14.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat14.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat14.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat14.x = max(u_xlat14.x, 0.0299999993);
        u_xlat14.x = min(u_xlat14.x, 0.800000012);
        u_xlat3.x = u_xlat14.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = _LightColor0.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_10.xyz;
    u_xlat4.xyz = vec3(u_xlat33) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat36 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat36);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb36 = _Fade<0.999000013;
    if(u_xlatb36){
        u_xlat26.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat26.xyxx, (-u_xlat26.xyxx)).xy;
        u_xlat26.xy = fract(u_xlat26.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat26;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat26.x : (-u_xlat26.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat26.y : (-u_xlat26.y);
            u_xlat26 = hlslcc_movcTemp;
        }
        u_xlat26.xy = u_xlat26.xy * vec2(4.0, 4.0);
        u_xlati26.xy = ivec2(u_xlat26.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati26.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati26.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati26.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati26.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = (-u_xlat36) * 0.0625 + _Fade;
        u_xlatb36 = u_xlat36<0.0;
        if(u_xlatb36){discard;}
    }
    u_xlatb36 = 1.0<_RetroColorLevels;
    if(u_xlatb36){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb26.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb26.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb26.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat36 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat36 = u_xlat36 + 0.5;
        u_xlat36 = u_xlat36 * 0.0625 + -0.5;
        u_xlat36 = u_xlat36 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat36);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat36 = vs_TEXCOORD4;
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat3.xyz = u_xlat3.xyz + (-unity_FogColor.xyz);
    u_xlat3.xyz = vec3(u_xlat36) * u_xlat3.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
"// 12947 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "SHADOWS_SCREEN" "VERTEXLIGHT_ON" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
vec4 u_xlat4;
mediump vec4 u_xlat16_4;
mediump vec3 u_xlat16_5;
vec4 u_xlat6;
mediump vec3 u_xlat16_6;
vec4 u_xlat7;
float u_xlat8;
float u_xlat24;
bool u_xlatb24;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat8 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat8;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat1.zzz + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat24 = max(abs(u_xlat2.z), 0.25);
    u_xlat24 = u_xlat24 * _RetroSnap;
    u_xlat2.xy = u_xlat2.xy / vec2(u_xlat24);
    u_xlat2.xy = roundEven(u_xlat2.xy);
    u_xlat2.xy = vec2(u_xlat24) * u_xlat2.xy;
    u_xlat3.xyz = u_xlat2.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat2.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat2.xxx + u_xlat3.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat2.zzz + u_xlat2.xyw;
    u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb24 = 0.0<_RetroSnap;
    u_xlat1.xyz = (bool(u_xlatb24)) ? u_xlat2.xyz : u_xlat1.xyz;
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat2;
    u_xlat2 = u_xlat2 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat2;
    u_xlat24 = u_xlat2.z * unity_FogParams.x;
    u_xlat24 = u_xlat24 * (-u_xlat24);
    vs_TEXCOORD4 = exp2(u_xlat24);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat24 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat3.xyz = vec3(u_xlat24) * u_xlat3.xyz;
    u_xlat24 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat4.xyz = vec3(u_xlat24) * _LightColor0.xyz;
    vs_TEXCOORD1.xyz = u_xlat4.xyz;
    u_xlat16_5.x = u_xlat3.y * u_xlat3.y;
    u_xlat16_5.x = u_xlat3.x * u_xlat3.x + (-u_xlat16_5.x);
    u_xlat16_4 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_4);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_4);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_4);
    u_xlat16_5.xyz = unity_SHC.xyz * u_xlat16_5.xxx + u_xlat16_6.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_6.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_6.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_6.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat4 = (-u_xlat1.xxxx) + unity_4LightPosX0;
    u_xlat6 = (-u_xlat1.yyyy) + unity_4LightPosY0;
    u_xlat7 = u_xlat3.yyyy * u_xlat6;
    u_xlat6 = u_xlat6 * u_xlat6;
    u_xlat6 = u_xlat4 * u_xlat4 + u_xlat6;
    u_xlat4 = u_xlat4 * u_xlat3.xxxx + u_xlat7;
    u_xlat7 = (-u_xlat1.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD6.xyz = (-u_xlat1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat1 = u_xlat7 * u_xlat3.zzzz + u_xlat4;
    u_xlat4 = u_xlat7 * u_xlat7 + u_xlat6;
    u_xlat4 = max(u_xlat4, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    vs_TEXCOORD7.xyz = u_xlat3.xyz;
    u_xlat3 = inversesqrt(u_xlat4);
    u_xlat4 = u_xlat4 * unity_4LightAtten0 + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat4 = vec4(1.0, 1.0, 1.0, 1.0) / u_xlat4;
    u_xlat1 = u_xlat1 * u_xlat3;
    u_xlat1 = max(u_xlat1, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat1 = u_xlat4 * u_xlat1;
    u_xlat3.xyz = u_xlat1.yyy * unity_LightColor[1].xyz;
    u_xlat3.xyz = unity_LightColor[0].xyz * u_xlat1.xxx + u_xlat3.xyz;
    u_xlat1.xyz = unity_LightColor[2].xyz * u_xlat1.zzz + u_xlat3.xyz;
    u_xlat1.xyz = unity_LightColor[3].xyz * u_xlat1.www + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + u_xlat16_5.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat24 = u_xlat2.y * _ProjectionParams.x;
    u_xlat1.w = u_xlat24 * 0.5;
    u_xlat1.xz = u_xlat2.xw * vec2(0.5, 0.5);
    vs_TEXCOORD3.zw = u_xlat2.zw;
    vs_TEXCOORD3.xy = u_xlat1.zz + u_xlat1.xw;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD8 = in_COLOR0.x;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
UNITY_LOCATION(3) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(4) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD4;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
mediump vec3 u_xlat16_11;
vec2 u_xlat15;
float u_xlat16;
mediump float u_xlat16_26;
vec2 u_xlat28;
ivec2 u_xlati28;
bvec2 u_xlatb28;
vec2 u_xlat32;
float u_xlat36;
mediump float u_xlat16_37;
float u_xlat39;
bool u_xlatb39;
float u_xlat40;
float u_xlat41;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat0.xyz = vec3(u_xlat36) * u_xlat0.xyz;
    u_xlat36 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat3.xyz = vec3(u_xlat36) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat36) + _WorldSpaceLightPos0.xyz;
    u_xlat36 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat4.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat36 = log2(u_xlat36);
    u_xlat36 = u_xlat36 * 10.0;
    u_xlat36 = exp2(u_xlat36);
    u_xlat36 = u_xlat36 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat39 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat39 * u_xlat39;
    u_xlat39 = u_xlat39 * u_xlat4.x;
    u_xlat39 = u_xlat39 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_37 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_37 = min(u_xlat16_37, 1.0);
        u_xlat16_37 = (-u_xlat16_37) + 1.0;
        u_xlat16_26 = sqrt(u_xlat16_37);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat16 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat16;
        u_xlat16 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat40 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat5.xyz = vec3(u_xlat40) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat32.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat32.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat32.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat40 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat41 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat40 = max(u_xlat40, u_xlat41);
        u_xlat40 = max(u_xlat40, 9.99999996e-13);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat40) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_26) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat16) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat16 = u_xlat16 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat16) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat16 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat5.xy = vec2(u_xlat16) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat16) + u_xlat3.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = vec3(u_xlat16) * u_xlat6.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat41 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat41 = inversesqrt(u_xlat41);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat41) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat15.x = log2(u_xlat16);
        u_xlat15.xy = u_xlat15.xx * vec2(260.0, 40.0);
        u_xlat15.xy = exp2(u_xlat15.xy);
        u_xlat15.xy = u_xlat15.xy * vec2(0.899999976, 0.0900000036);
        u_xlat15.x = u_xlat15.y + u_xlat15.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat15.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat15.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat15.x = max(u_xlat15.x, 0.0299999993);
        u_xlat15.x = min(u_xlat15.x, 0.800000012);
        u_xlat3.x = u_xlat15.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat4.x = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat4.x = u_xlat4.x * u_xlat16 + _LightShadowData.x;
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz * u_xlat4.xxx + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = u_xlat4.xxx * _LightColor0.xyz;
    u_xlat16_11.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = u_xlat16_10.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_11.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat39) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat39 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat39);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb39 = _Fade<0.999000013;
    if(u_xlatb39){
        u_xlat28.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat28.xyxx, (-u_xlat28.xyxx)).xy;
        u_xlat28.xy = fract(u_xlat28.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat28;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat28.x : (-u_xlat28.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat28.y : (-u_xlat28.y);
            u_xlat28 = hlslcc_movcTemp;
        }
        u_xlat28.xy = u_xlat28.xy * vec2(4.0, 4.0);
        u_xlati28.xy = ivec2(u_xlat28.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati28.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati28.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati28.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = (-u_xlat39) * 0.0625 + _Fade;
        u_xlatb39 = u_xlat39<0.0;
        if(u_xlatb39){discard;}
    }
    u_xlatb39 = 1.0<_RetroColorLevels;
    if(u_xlatb39){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb28.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb28.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb28.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = u_xlat39 * 0.0625 + -0.5;
        u_xlat39 = u_xlat39 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat39);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat39 = vs_TEXCOORD4;
    u_xlat39 = clamp(u_xlat39, 0.0, 1.0);
    u_xlat3.xyz = u_xlat3.xyz + (-unity_FogColor.xyz);
    u_xlat3.xyz = vec3(u_xlat39) * u_xlat3.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "SHADOWS_SCREEN" "VERTEXLIGHT_ON" }
"// 13311 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
vec3 u_xlat4;
vec4 u_xlat5;
mediump vec3 u_xlat16_5;
vec4 u_xlat6;
mediump vec4 u_xlat16_6;
vec4 u_xlat7;
mediump vec3 u_xlat16_7;
vec4 u_xlat8;
float u_xlat9;
float u_xlat27;
int u_xlati27;
uint u_xlatu27;
bool u_xlatb27;
float u_xlat28;
mediump float u_xlat16_32;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat9 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat9;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlatb27 = 0.0<_RetroSnap;
    if(u_xlatb27){
        u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 1)].xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati27].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 2)].xyz * u_xlat1.zzz + u_xlat2.xyz;
        u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 3)].xyz;
        u_xlat28 = max(abs(u_xlat2.z), 0.25);
        u_xlat28 = u_xlat28 * _RetroSnap;
        u_xlat2.xy = u_xlat2.xy / vec2(u_xlat28);
        u_xlat2.xy = roundEven(u_xlat2.xy);
        u_xlat2.xy = vec2(u_xlat28) * u_xlat2.xy;
        u_xlat3.xyz = u_xlat2.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 1)].xyz;
        u_xlat2.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati27].xyz * u_xlat2.xxx + u_xlat3.xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 2)].xyz * u_xlat2.zzz + u_xlat2.xyw;
        u_xlat1.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 3)].xyz;
    }
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat1.zzzz + u_xlat2;
    u_xlat2 = u_xlat2 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)];
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat27 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat3.xyz = vec3(u_xlat27) * u_xlat3.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    vs_TEXCOORD6.xyz = (-u_xlat1.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat27 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat4.xyz = vec3(u_xlat27) * _LightColor0.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_5.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_5.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_5.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_6 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_7.x = dot(unity_SHBr, u_xlat16_6);
    u_xlat16_7.y = dot(unity_SHBg, u_xlat16_6);
    u_xlat16_7.z = dot(unity_SHBb, u_xlat16_6);
    u_xlat16_32 = u_xlat3.y * u_xlat3.y;
    u_xlat16_32 = u_xlat3.x * u_xlat3.x + (-u_xlat16_32);
    u_xlat16_6.xyz = unity_SHC.xyz * vec3(u_xlat16_32) + u_xlat16_7.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat6 = (-u_xlat1.xxxx) + unity_4LightPosX0;
    u_xlat7 = (-u_xlat1.yyyy) + unity_4LightPosY0;
    u_xlat1 = (-u_xlat1.zzzz) + unity_4LightPosZ0;
    u_xlat8 = u_xlat7 * u_xlat7;
    u_xlat8 = u_xlat6 * u_xlat6 + u_xlat8;
    u_xlat8 = u_xlat1 * u_xlat1 + u_xlat8;
    u_xlat8 = max(u_xlat8, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat7 = u_xlat3.yyyy * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat3.xxxx + u_xlat7;
    u_xlat1 = u_xlat1 * u_xlat3.zzzz + u_xlat6;
    u_xlat6 = inversesqrt(u_xlat8);
    u_xlat1 = u_xlat1 * u_xlat6;
    u_xlat1 = max(u_xlat1, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat8 * unity_4LightAtten0 + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat6 = vec4(1.0, 1.0, 1.0, 1.0) / u_xlat6;
    u_xlat1 = u_xlat1 * u_xlat6;
    u_xlat8.xyz = u_xlat1.yyy * unity_LightColor[1].xyz;
    u_xlat8.xyz = unity_LightColor[0].xyz * u_xlat1.xxx + u_xlat8.xyz;
    u_xlat1.xyz = unity_LightColor[2].xyz * u_xlat1.zzz + u_xlat8.xyz;
    u_xlat1.xyz = unity_LightColor[3].xyz * u_xlat1.www + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + u_xlat16_5.xyz;
    u_xlat8.xz = u_xlat2.xw * vec2(0.5, 0.5);
    u_xlat27 = u_xlat2.y * _ProjectionParams.x;
    u_xlat8.w = u_xlat27 * 0.5;
    vs_TEXCOORD3.xy = u_xlat8.zz + u_xlat8.xw;
    u_xlat5 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat5 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat5;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat5;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat5 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat5 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat5;
    u_xlat5 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat5;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat5;
    u_xlat0.x = u_xlat2.z * unity_FogParams.x;
    u_xlat0.x = u_xlat0.x * (-u_xlat0.x);
    vs_TEXCOORD4 = exp2(u_xlat0.x);
    gl_Position = u_xlat2;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat4.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    vs_TEXCOORD3.zw = u_xlat2.zw;
    vs_TEXCOORD7.xyz = u_xlat3.xyz;
    vs_TEXCOORD8 = in_COLOR0.x;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
UNITY_LOCATION(3) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(4) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD4;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
mediump vec3 u_xlat16_11;
vec2 u_xlat15;
float u_xlat16;
mediump float u_xlat16_26;
vec2 u_xlat28;
ivec2 u_xlati28;
bvec2 u_xlatb28;
vec2 u_xlat32;
float u_xlat36;
mediump float u_xlat16_37;
float u_xlat39;
bool u_xlatb39;
float u_xlat40;
float u_xlat41;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat0.xyz = vec3(u_xlat36) * u_xlat0.xyz;
    u_xlat36 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat3.xyz = vec3(u_xlat36) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat36) + _WorldSpaceLightPos0.xyz;
    u_xlat36 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat4.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat36 = log2(u_xlat36);
    u_xlat36 = u_xlat36 * 10.0;
    u_xlat36 = exp2(u_xlat36);
    u_xlat36 = u_xlat36 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat39 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat39 * u_xlat39;
    u_xlat39 = u_xlat39 * u_xlat4.x;
    u_xlat39 = u_xlat39 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_37 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_37 = min(u_xlat16_37, 1.0);
        u_xlat16_37 = (-u_xlat16_37) + 1.0;
        u_xlat16_26 = sqrt(u_xlat16_37);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat16 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat16;
        u_xlat16 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat40 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat5.xyz = vec3(u_xlat40) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat32.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat32.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat32.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat40 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat41 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat40 = max(u_xlat40, u_xlat41);
        u_xlat40 = max(u_xlat40, 9.99999996e-13);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat40) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_26) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat16) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat16 = u_xlat16 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat16) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat16 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat5.xy = vec2(u_xlat16) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat16) + u_xlat3.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = vec3(u_xlat16) * u_xlat6.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat41 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat41 = inversesqrt(u_xlat41);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat41) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat15.x = log2(u_xlat16);
        u_xlat15.xy = u_xlat15.xx * vec2(260.0, 40.0);
        u_xlat15.xy = exp2(u_xlat15.xy);
        u_xlat15.xy = u_xlat15.xy * vec2(0.899999976, 0.0900000036);
        u_xlat15.x = u_xlat15.y + u_xlat15.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat15.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat15.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat15.x = max(u_xlat15.x, 0.0299999993);
        u_xlat15.x = min(u_xlat15.x, 0.800000012);
        u_xlat3.x = u_xlat15.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat4.x = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat4.x = u_xlat4.x * u_xlat16 + _LightShadowData.x;
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz * u_xlat4.xxx + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = u_xlat4.xxx * _LightColor0.xyz;
    u_xlat16_11.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = u_xlat16_10.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_11.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat39) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat39 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat39);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb39 = _Fade<0.999000013;
    if(u_xlatb39){
        u_xlat28.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat28.xyxx, (-u_xlat28.xyxx)).xy;
        u_xlat28.xy = fract(u_xlat28.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat28;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat28.x : (-u_xlat28.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat28.y : (-u_xlat28.y);
            u_xlat28 = hlslcc_movcTemp;
        }
        u_xlat28.xy = u_xlat28.xy * vec2(4.0, 4.0);
        u_xlati28.xy = ivec2(u_xlat28.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati28.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati28.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati28.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = (-u_xlat39) * 0.0625 + _Fade;
        u_xlatb39 = u_xlat39<0.0;
        if(u_xlatb39){discard;}
    }
    u_xlatb39 = 1.0<_RetroColorLevels;
    if(u_xlatb39){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb28.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb28.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb28.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = u_xlat39 * 0.0625 + -0.5;
        u_xlat39 = u_xlat39 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat39);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat39 = vs_TEXCOORD4;
    u_xlat39 = clamp(u_xlat39, 0.0, 1.0);
    u_xlat3.xyz = u_xlat3.xyz + (-unity_FogColor.xyz);
    u_xlat3.xyz = vec3(u_xlat39) * u_xlat3.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
"// 13630 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "VERTEXLIGHT_ON" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
vec4 u_xlat4;
mediump vec4 u_xlat16_4;
mediump vec3 u_xlat16_5;
vec4 u_xlat6;
mediump vec3 u_xlat16_6;
vec4 u_xlat7;
float u_xlat8;
float u_xlat24;
bool u_xlatb24;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat8 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat8;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat1.zzz + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat24 = max(abs(u_xlat2.z), 0.25);
    u_xlat24 = u_xlat24 * _RetroSnap;
    u_xlat2.xy = u_xlat2.xy / vec2(u_xlat24);
    u_xlat2.xy = roundEven(u_xlat2.xy);
    u_xlat2.xy = vec2(u_xlat24) * u_xlat2.xy;
    u_xlat3.xyz = u_xlat2.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat2.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat2.xxx + u_xlat3.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat2.zzz + u_xlat2.xyw;
    u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb24 = 0.0<_RetroSnap;
    u_xlat1.xyz = (bool(u_xlatb24)) ? u_xlat2.xyz : u_xlat1.xyz;
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat2;
    u_xlat2 = u_xlat2 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat2;
    u_xlat24 = u_xlat2.z * unity_FogParams.x;
    u_xlat24 = u_xlat24 * (-u_xlat24);
    vs_TEXCOORD4 = exp2(u_xlat24);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat24 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat3.xyz = vec3(u_xlat24) * u_xlat3.xyz;
    u_xlat24 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat4.xyz = vec3(u_xlat24) * _LightColor0.xyz;
    vs_TEXCOORD1.xyz = u_xlat4.xyz;
    u_xlat16_5.x = u_xlat3.y * u_xlat3.y;
    u_xlat16_5.x = u_xlat3.x * u_xlat3.x + (-u_xlat16_5.x);
    u_xlat16_4 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_4);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_4);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_4);
    u_xlat16_5.xyz = unity_SHC.xyz * u_xlat16_5.xxx + u_xlat16_6.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_6.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_6.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_6.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat4 = (-u_xlat1.xxxx) + unity_4LightPosX0;
    u_xlat6 = (-u_xlat1.yyyy) + unity_4LightPosY0;
    u_xlat7 = u_xlat3.yyyy * u_xlat6;
    u_xlat6 = u_xlat6 * u_xlat6;
    u_xlat6 = u_xlat4 * u_xlat4 + u_xlat6;
    u_xlat4 = u_xlat4 * u_xlat3.xxxx + u_xlat7;
    u_xlat7 = (-u_xlat1.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD6.xyz = (-u_xlat1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat1 = u_xlat7 * u_xlat3.zzzz + u_xlat4;
    u_xlat4 = u_xlat7 * u_xlat7 + u_xlat6;
    u_xlat4 = max(u_xlat4, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    vs_TEXCOORD7.xyz = u_xlat3.xyz;
    u_xlat3 = inversesqrt(u_xlat4);
    u_xlat4 = u_xlat4 * unity_4LightAtten0 + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat4 = vec4(1.0, 1.0, 1.0, 1.0) / u_xlat4;
    u_xlat1 = u_xlat1 * u_xlat3;
    u_xlat1 = max(u_xlat1, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat1 = u_xlat4 * u_xlat1;
    u_xlat3.xyz = u_xlat1.yyy * unity_LightColor[1].xyz;
    u_xlat3.xyz = unity_LightColor[0].xyz * u_xlat1.xxx + u_xlat3.xyz;
    u_xlat1.xyz = unity_LightColor[2].xyz * u_xlat1.zzz + u_xlat3.xyz;
    u_xlat1.xyz = unity_LightColor[3].xyz * u_xlat1.www + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + u_xlat16_5.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat24 = u_xlat2.y * _ProjectionParams.x;
    u_xlat1.w = u_xlat24 * 0.5;
    u_xlat1.xz = u_xlat2.xw * vec2(0.5, 0.5);
    vs_TEXCOORD3.zw = u_xlat2.zw;
    vs_TEXCOORD3.xy = u_xlat1.zz + u_xlat1.xw;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD8 = in_COLOR0.x;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
UNITY_LOCATION(3) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(4) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD4;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
mediump vec3 u_xlat16_11;
vec2 u_xlat15;
float u_xlat16;
mediump float u_xlat16_26;
vec2 u_xlat28;
ivec2 u_xlati28;
bvec2 u_xlatb28;
vec2 u_xlat32;
float u_xlat36;
mediump float u_xlat16_37;
float u_xlat39;
bool u_xlatb39;
float u_xlat40;
float u_xlat41;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat0.xyz = vec3(u_xlat36) * u_xlat0.xyz;
    u_xlat36 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat3.xyz = vec3(u_xlat36) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat36) + _WorldSpaceLightPos0.xyz;
    u_xlat36 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat4.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat36 = log2(u_xlat36);
    u_xlat36 = u_xlat36 * 10.0;
    u_xlat36 = exp2(u_xlat36);
    u_xlat36 = u_xlat36 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat39 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat39 * u_xlat39;
    u_xlat39 = u_xlat39 * u_xlat4.x;
    u_xlat39 = u_xlat39 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_37 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_37 = min(u_xlat16_37, 1.0);
        u_xlat16_37 = (-u_xlat16_37) + 1.0;
        u_xlat16_26 = sqrt(u_xlat16_37);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat16 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat16;
        u_xlat16 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat40 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat5.xyz = vec3(u_xlat40) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat32.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat32.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat32.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat40 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat41 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat40 = max(u_xlat40, u_xlat41);
        u_xlat40 = max(u_xlat40, 9.99999996e-13);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat40) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_26) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat16) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat16 = u_xlat16 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat16) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat16 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat5.xy = vec2(u_xlat16) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat16) + u_xlat3.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = vec3(u_xlat16) * u_xlat6.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat41 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat41 = inversesqrt(u_xlat41);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat41) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat15.x = log2(u_xlat16);
        u_xlat15.xy = u_xlat15.xx * vec2(260.0, 40.0);
        u_xlat15.xy = exp2(u_xlat15.xy);
        u_xlat15.xy = u_xlat15.xy * vec2(0.899999976, 0.0900000036);
        u_xlat15.x = u_xlat15.y + u_xlat15.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat15.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat15.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat15.x = max(u_xlat15.x, 0.0299999993);
        u_xlat15.x = min(u_xlat15.x, 0.800000012);
        u_xlat3.x = u_xlat15.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat4.x = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat4.x = u_xlat4.x * u_xlat16 + _LightShadowData.x;
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz * u_xlat4.xxx + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = u_xlat4.xxx * _LightColor0.xyz;
    u_xlat16_11.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = u_xlat16_10.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_11.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat39) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat39 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat39);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb39 = _Fade<0.999000013;
    if(u_xlatb39){
        u_xlat28.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat28.xyxx, (-u_xlat28.xyxx)).xy;
        u_xlat28.xy = fract(u_xlat28.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat28;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat28.x : (-u_xlat28.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat28.y : (-u_xlat28.y);
            u_xlat28 = hlslcc_movcTemp;
        }
        u_xlat28.xy = u_xlat28.xy * vec2(4.0, 4.0);
        u_xlati28.xy = ivec2(u_xlat28.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati28.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati28.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati28.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = (-u_xlat39) * 0.0625 + _Fade;
        u_xlatb39 = u_xlat39<0.0;
        if(u_xlatb39){discard;}
    }
    u_xlatb39 = 1.0<_RetroColorLevels;
    if(u_xlatb39){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb28.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb28.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb28.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = u_xlat39 * 0.0625 + -0.5;
        u_xlat39 = u_xlat39 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat39);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat39 = vs_TEXCOORD4;
    u_xlat39 = clamp(u_xlat39, 0.0, 1.0);
    u_xlat3.xyz = u_xlat3.xyz + (-unity_FogColor.xyz);
    u_xlat3.xyz = vec3(u_xlat39) * u_xlat3.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "VERTEXLIGHT_ON" }
"// 13311 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	float _Push;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD4;
out mediump float vs_TEXCOORD8;
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD6;
out highp vec3 vs_TEXCOORD7;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
vec3 u_xlat4;
vec4 u_xlat5;
mediump vec3 u_xlat16_5;
vec4 u_xlat6;
mediump vec4 u_xlat16_6;
vec4 u_xlat7;
mediump vec3 u_xlat16_7;
vec4 u_xlat8;
float u_xlat9;
float u_xlat27;
int u_xlati27;
uint u_xlatu27;
bool u_xlatb27;
float u_xlat28;
mediump float u_xlat16_32;
void main()
{
    u_xlat0.x = (-in_TEXCOORD1.w) + _Push;
    u_xlat0.x = u_xlat0.x * 2.22222233;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat9 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat9;
    u_xlat0.xyz = in_TEXCOORD1.xyz * u_xlat0.xxx + in_POSITION0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlatb27 = 0.0<_RetroSnap;
    if(u_xlatb27){
        u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 1)].xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati27].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 2)].xyz * u_xlat1.zzz + u_xlat2.xyz;
        u_xlat2.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 3)].xyz;
        u_xlat28 = max(abs(u_xlat2.z), 0.25);
        u_xlat28 = u_xlat28 * _RetroSnap;
        u_xlat2.xy = u_xlat2.xy / vec2(u_xlat28);
        u_xlat2.xy = roundEven(u_xlat2.xy);
        u_xlat2.xy = vec2(u_xlat28) * u_xlat2.xy;
        u_xlat3.xyz = u_xlat2.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 1)].xyz;
        u_xlat2.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati27].xyz * u_xlat2.xxx + u_xlat3.xyz;
        u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 2)].xyz * u_xlat2.zzz + u_xlat2.xyw;
        u_xlat1.xyz = u_xlat2.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 3)].xyz;
    }
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat1.zzzz + u_xlat2;
    u_xlat2 = u_xlat2 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)];
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat27 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat3.xyz = vec3(u_xlat27) * u_xlat3.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    vs_TEXCOORD6.xyz = (-u_xlat1.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat27 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat4.xyz = vec3(u_xlat27) * _LightColor0.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_5.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_5.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_5.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_6 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_7.x = dot(unity_SHBr, u_xlat16_6);
    u_xlat16_7.y = dot(unity_SHBg, u_xlat16_6);
    u_xlat16_7.z = dot(unity_SHBb, u_xlat16_6);
    u_xlat16_32 = u_xlat3.y * u_xlat3.y;
    u_xlat16_32 = u_xlat3.x * u_xlat3.x + (-u_xlat16_32);
    u_xlat16_6.xyz = unity_SHC.xyz * vec3(u_xlat16_32) + u_xlat16_7.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat6 = (-u_xlat1.xxxx) + unity_4LightPosX0;
    u_xlat7 = (-u_xlat1.yyyy) + unity_4LightPosY0;
    u_xlat1 = (-u_xlat1.zzzz) + unity_4LightPosZ0;
    u_xlat8 = u_xlat7 * u_xlat7;
    u_xlat8 = u_xlat6 * u_xlat6 + u_xlat8;
    u_xlat8 = u_xlat1 * u_xlat1 + u_xlat8;
    u_xlat8 = max(u_xlat8, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat7 = u_xlat3.yyyy * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat3.xxxx + u_xlat7;
    u_xlat1 = u_xlat1 * u_xlat3.zzzz + u_xlat6;
    u_xlat6 = inversesqrt(u_xlat8);
    u_xlat1 = u_xlat1 * u_xlat6;
    u_xlat1 = max(u_xlat1, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat8 * unity_4LightAtten0 + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat6 = vec4(1.0, 1.0, 1.0, 1.0) / u_xlat6;
    u_xlat1 = u_xlat1 * u_xlat6;
    u_xlat8.xyz = u_xlat1.yyy * unity_LightColor[1].xyz;
    u_xlat8.xyz = unity_LightColor[0].xyz * u_xlat1.xxx + u_xlat8.xyz;
    u_xlat1.xyz = unity_LightColor[2].xyz * u_xlat1.zzz + u_xlat8.xyz;
    u_xlat1.xyz = unity_LightColor[3].xyz * u_xlat1.www + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + u_xlat16_5.xyz;
    u_xlat8.xz = u_xlat2.xw * vec2(0.5, 0.5);
    u_xlat27 = u_xlat2.y * _ProjectionParams.x;
    u_xlat8.w = u_xlat27 * 0.5;
    vs_TEXCOORD3.xy = u_xlat8.zz + u_xlat8.xw;
    u_xlat5 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat5 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat5;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat5;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat5 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat5 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat5;
    u_xlat5 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat5;
    vs_TEXCOORD5 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat5;
    u_xlat0.x = u_xlat2.z * unity_FogParams.x;
    u_xlat0.x = u_xlat0.x * (-u_xlat0.x);
    vs_TEXCOORD4 = exp2(u_xlat0.x);
    gl_Position = u_xlat2;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xyz = u_xlat4.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    vs_TEXCOORD3.zw = u_xlat2.zw;
    vs_TEXCOORD7.xyz = u_xlat3.xyz;
    vs_TEXCOORD8 = in_COLOR0.x;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	float _Wet;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _FilmTex;
UNITY_LOCATION(3) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(4) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD4;
in mediump  float vs_TEXCOORD8;
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD6;
in highp  vec3 vs_TEXCOORD7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec4 u_xlat4;
mediump vec2 u_xlat10_4;
ivec2 u_xlati4;
bool u_xlatb4;
vec3 u_xlat5;
bvec2 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat9;
mediump vec3 u_xlat16_10;
mediump vec3 u_xlat16_11;
vec2 u_xlat15;
float u_xlat16;
mediump float u_xlat16_26;
vec2 u_xlat28;
ivec2 u_xlati28;
bvec2 u_xlatb28;
vec2 u_xlat32;
float u_xlat36;
mediump float u_xlat16_37;
float u_xlat39;
bool u_xlatb39;
float u_xlat40;
float u_xlat41;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1 = u_xlat16_0.xxyz + vec4(-0.449999988, -0.159999996, -0.00600000005, -0.00600000005);
    u_xlat16_2.y = u_xlat16_0.y * 2.0 + -0.5;
    u_xlat16_2.z = (-u_xlat16_0.x) + 0.449999988;
    u_xlat16_2.x = u_xlat16_1.x;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.550000012, 0.550000012, 0.550000012) + vs_TEXCOORD7.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat0.xyz = vec3(u_xlat36) * u_xlat0.xyz;
    u_xlat36 = dot(vs_TEXCOORD6.xyz, vs_TEXCOORD6.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat3.xyz = vec3(u_xlat36) * vs_TEXCOORD6.xyz;
    u_xlat4.xyz = vs_TEXCOORD6.xyz * vec3(u_xlat36) + _WorldSpaceLightPos0.xyz;
    u_xlat36 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat4.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat36 = clamp(u_xlat36, 0.0, 1.0);
    u_xlat36 = log2(u_xlat36);
    u_xlat36 = u_xlat36 * 10.0;
    u_xlat36 = exp2(u_xlat36);
    u_xlat36 = u_xlat36 * 0.0700000003;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat3.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat39 = (-u_xlat0.x) + 1.0;
    u_xlat4.x = u_xlat39 * u_xlat39;
    u_xlat39 = u_xlat39 * u_xlat4.x;
    u_xlat39 = u_xlat39 * 0.0500000007;
    u_xlat16_1.xyz = vec3(vs_TEXCOORD8) * u_xlat16_1.yzw + vec3(0.159999996, 0.00600000005, 0.00600000005);
    u_xlatb4 = 0.0<_Wet;
    if(u_xlatb4){
        u_xlat10_4.xy = texture(_BumpMap, vs_TEXCOORD0.xy).yw;
        u_xlat16_2.xy = u_xlat10_4.yx * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
        u_xlat16_37 = dot(u_xlat16_2.xy, u_xlat16_2.xy);
        u_xlat16_37 = min(u_xlat16_37, 1.0);
        u_xlat16_37 = (-u_xlat16_37) + 1.0;
        u_xlat16_26 = sqrt(u_xlat16_37);
        u_xlat4.xy = vs_TEXCOORD0.xy * vec2(1.70000005, 1.70000005) + vec2(0.200000003, 0.200000003);
        u_xlat10_4.x = texture(_FilmTex, u_xlat4.xy).x;
        u_xlat4.x = u_xlat10_4.x + -0.519999981;
        u_xlat4.x = u_xlat4.x * 4.99999905;
        u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
        u_xlat16 = u_xlat4.x * -2.0 + 3.0;
        u_xlat4.x = u_xlat4.x * u_xlat4.x;
        u_xlat4.x = u_xlat4.x * u_xlat16;
        u_xlat16 = u_xlat4.x * 0.75;
        u_xlat4.x = u_xlat4.x * -0.899999976 + 1.29999995;
        u_xlat4.xz = u_xlat16_2.xy * u_xlat4.xx;
        u_xlat40 = dot(vs_TEXCOORD7.xyz, vs_TEXCOORD7.xyz);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat5.xyz = vec3(u_xlat40) * vs_TEXCOORD7.xyz;
        u_xlat6.xyz = dFdx(vs_TEXCOORD6.yzx);
        u_xlat7.xyz = dFdy(vs_TEXCOORD6.zxy);
        u_xlat8.xy = dFdx(vs_TEXCOORD0.xy);
        u_xlat32.xy = dFdy(vs_TEXCOORD0.xy);
        u_xlat9.xyz = u_xlat5.yzx * u_xlat7.xyz;
        u_xlat7.xyz = u_xlat7.zxy * u_xlat5.zxy + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat5.zxy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat5.yzx * u_xlat6.yzx + (-u_xlat9.xyz);
        u_xlat9.xyz = u_xlat32.xxx * u_xlat6.xyz;
        u_xlat9.xyz = u_xlat7.xyz * u_xlat8.xxx + u_xlat9.xyz;
        u_xlat6.xyz = u_xlat32.yyy * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat7.xyz * u_xlat8.yyy + u_xlat6.xyz;
        u_xlat40 = dot(u_xlat9.xyz, u_xlat9.xyz);
        u_xlat41 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat40 = max(u_xlat40, u_xlat41);
        u_xlat40 = max(u_xlat40, 9.99999996e-13);
        u_xlat40 = inversesqrt(u_xlat40);
        u_xlat6.xyz = u_xlat4.zzz * u_xlat6.xyz;
        u_xlat6.xyz = u_xlat9.xyz * u_xlat4.xxx + u_xlat6.xyz;
        u_xlat4.xzw = vec3(u_xlat40) * u_xlat6.xyz;
        u_xlat4.xzw = u_xlat5.xyz * vec3(u_xlat16_26) + u_xlat4.xzw;
        u_xlat5.x = dot(u_xlat4.xzw, u_xlat4.xzw);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat4.xzw = u_xlat4.xzw * u_xlat5.xxx;
        u_xlat5.xyz = (-u_xlat16_1.xyz) + vec3(0.129999995, 0.00400000019, 0.00499999989);
        u_xlat5.xyz = vec3(u_xlat16) * u_xlat5.xyz + u_xlat16_1.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat16 = u_xlat16 * 0.379999995 + 0.720000029;
        u_xlat1.xyz = vec3(u_xlat16) * u_xlat5.xyz;
        u_xlat5.xy = u_xlat3.yx * vec2(0.0, 1.0);
        u_xlat5.xy = u_xlat3.zy * vec2(1.0, 0.0) + (-u_xlat5.xy);
        u_xlat5.xy = u_xlat5.xy + vec2(9.99999975e-05, 0.0);
        u_xlat16 = dot(u_xlat5.xy, u_xlat5.xy);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat5.xy = vec2(u_xlat16) * u_xlat5.xy;
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5) + vec3(0.0, 0.899999976, 0.0);
        u_xlat7.xz = u_xlat5.xy * vec2(0.449999988, 0.449999988);
        u_xlat7.y = 0.0;
        u_xlat6.xyz = u_xlat6.xyz + u_xlat7.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = u_xlat6.xyz * vec3(u_xlat16) + u_xlat3.xyz;
        u_xlat16 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat16 = inversesqrt(u_xlat16);
        u_xlat6.xyz = vec3(u_xlat16) * u_xlat6.xyz;
        u_xlat16 = dot(u_xlat4.xzw, u_xlat6.xyz);
        u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
        u_xlat6.xyz = u_xlat3.xyz * vec3(0.400000006, 0.400000006, 0.400000006) + vec3(0.0, 0.349999994, 0.0);
        u_xlat5.xz = u_xlat5.xy * vec2(0.800000012, 0.800000012);
        u_xlat5.y = 0.0;
        u_xlat5.xyz = (-u_xlat5.xyz) + u_xlat6.xyz;
        u_xlat41 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat41 = inversesqrt(u_xlat41);
        u_xlat3.xyz = u_xlat5.xyz * vec3(u_xlat41) + u_xlat3.xyz;
        u_xlat5.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat5.x = inversesqrt(u_xlat5.x);
        u_xlat3.xyz = u_xlat3.xyz * u_xlat5.xxx;
        u_xlat3.x = dot(u_xlat4.xzw, u_xlat3.xyz);
        u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
        u_xlat15.x = log2(u_xlat16);
        u_xlat15.xy = u_xlat15.xx * vec2(260.0, 40.0);
        u_xlat15.xy = exp2(u_xlat15.xy);
        u_xlat15.xy = u_xlat15.xy * vec2(0.899999976, 0.0900000036);
        u_xlat15.x = u_xlat15.y + u_xlat15.x;
        u_xlat3.x = log2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 200.0;
        u_xlat3.x = exp2(u_xlat3.x);
        u_xlat3.x = u_xlat3.x * 0.5 + u_xlat15.x;
        u_xlat16_2.x = dot(unity_SHAr.yw, vec2(1.0, 1.0));
        u_xlat16_2.y = dot(unity_SHAg.yw, vec2(1.0, 1.0));
        u_xlat16_2.z = dot(unity_SHAb.yw, vec2(1.0, 1.0));
        u_xlat16_2.xyz = u_xlat16_2.xyz + (-unity_SHC.xyz);
        u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
        u_xlat16_2.xyz = _LightColor0.xyz * vec3(0.200000003, 0.200000003, 0.200000003) + u_xlat16_2.xyz;
        u_xlat15.x = dot(u_xlat16_2.xyz, vec3(0.300000012, 0.600000024, 0.100000001));
        u_xlat15.x = max(u_xlat15.x, 0.0299999993);
        u_xlat15.x = min(u_xlat15.x, 0.800000012);
        u_xlat3.x = u_xlat15.x * u_xlat3.x;
        u_xlat3.x = u_xlat3.x * _Wet;
        u_xlat3.x = min(u_xlat3.x, 0.800000012);
        u_xlat3.xyz = u_xlat3.xxx * vec3(1.0, 0.930000007, 0.899999976);
        u_xlat16_1.xyz = u_xlat1.xyz;
    } else {
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(0.0);
        u_xlat3.z = float(0.0);
    }
    vec3 txVec0 = vec3(vs_TEXCOORD5.xy,vs_TEXCOORD5.z);
    u_xlat4.x = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat16 = (-_LightShadowData.x) + 1.0;
    u_xlat4.x = u_xlat4.x * u_xlat16 + _LightShadowData.x;
    u_xlat16_2.xyz = vs_TEXCOORD1.xyz * u_xlat4.xxx + vs_TEXCOORD2.xyz;
    u_xlat16_10.xyz = u_xlat4.xxx * _LightColor0.xyz;
    u_xlat16_11.xyz = vs_TEXCOORD2.xyz * vec3(0.300000012, 0.300000012, 0.300000012);
    u_xlat16_10.xyz = u_xlat16_10.xyz * vec3(0.75, 0.75, 0.75) + u_xlat16_11.xyz;
    u_xlat4.xyz = vec3(u_xlat36) * u_xlat16_10.xyz;
    u_xlat4.xyz = u_xlat16_1.xyz * u_xlat16_2.xyz + u_xlat4.xyz;
    u_xlat4.xyz = vec3(u_xlat39) * vs_TEXCOORD2.xyz + u_xlat4.xyz;
    u_xlat3.xyz = u_xlat3.xyz + u_xlat4.xyz;
    u_xlat39 = max(vs_TEXCOORD3.w, 9.99999975e-05);
    u_xlat4.xy = vs_TEXCOORD3.xy / vec2(u_xlat39);
    u_xlat4.xy = u_xlat4.xy * _ScreenParams.xy;
    u_xlatb39 = _Fade<0.999000013;
    if(u_xlatb39){
        u_xlat28.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb5.xy = greaterThanEqual(u_xlat28.xyxx, (-u_xlat28.xyxx)).xy;
        u_xlat28.xy = fract(u_xlat28.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat28;
            hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat28.x : (-u_xlat28.x);
            hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat28.y : (-u_xlat28.y);
            u_xlat28 = hlslcc_movcTemp;
        }
        u_xlat28.xy = u_xlat28.xy * vec2(4.0, 4.0);
        u_xlati28.xy = ivec2(u_xlat28.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati28.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati28.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati28.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati28.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = (-u_xlat39) * 0.0625 + _Fade;
        u_xlatb39 = u_xlat39<0.0;
        if(u_xlatb39){discard;}
    }
    u_xlatb39 = 1.0<_RetroColorLevels;
    if(u_xlatb39){
        u_xlat4.xy = abs(u_xlat4.xy) * vec2(0.25, 0.25);
        u_xlatb28.xy = greaterThanEqual(u_xlat4.xyxy, (-u_xlat4.xyxy)).xy;
        u_xlat4.xy = fract(u_xlat4.xy);
        {
            vec4 hlslcc_movcTemp = u_xlat4;
            hlslcc_movcTemp.x = (u_xlatb28.x) ? u_xlat4.x : (-u_xlat4.x);
            hlslcc_movcTemp.y = (u_xlatb28.y) ? u_xlat4.y : (-u_xlat4.y);
            u_xlat4 = hlslcc_movcTemp;
        }
        u_xlat4.xy = u_xlat4.xy * vec2(4.0, 4.0);
        u_xlati4.xy = ivec2(u_xlat4.xy);
        u_xlat0.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati4.x].yzw);
        u_xlat0.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati4.x]);
        u_xlat0.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati4.x]);
        u_xlat39 = dot(u_xlat0, ImmCB_0[u_xlati4.y]);
        u_xlat39 = u_xlat39 + 0.5;
        u_xlat39 = u_xlat39 * 0.0625 + -0.5;
        u_xlat39 = u_xlat39 * _RetroDither;
        u_xlat4.xyz = u_xlat3.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat39);
        u_xlat4.xyz = u_xlat4.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat4.xyz = floor(u_xlat4.xyz);
        u_xlat3.xyz = u_xlat4.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat39 = vs_TEXCOORD4;
    u_xlat39 = clamp(u_xlat39, 0.0, 1.0);
    u_xlat3.xyz = u_xlat3.xyz + (-unity_FogColor.xyz);
    u_xlat3.xyz = vec3(u_xlat39) * u_xlat3.xyz + unity_FogColor.xyz;
    SV_Target0.xyz = u_xlat3.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
"// 13630 bytes of SPIR-V for Vulkan, which is not text"
}
}
}
}
}