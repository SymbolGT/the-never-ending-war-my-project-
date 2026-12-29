//////////////////////////////////////////
//
// NOTE: This is *not* a valid shader file
//
///////////////////////////////////////////
Shader "War/Gash" {
Properties {

_MainTex ("Muscle", 2D) = "white" { }

_Color ("Color", Color) = (1,1,1,1)

_Alpha ("Alpha", Range(0, 1)) = 1.0

_Deep ("Deep", Range(0, 1)) = 0.6000000238418579

_Fade ("Fade", Range(0, 1)) = 1.0

}
SubShader {
 Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent-19" "RenderType" = "Transparent" }
 Pass {
  Tags { "IGNOREPROJECTOR" = "true" "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Transparent-19" "RenderType" = "Transparent" }
 ZWrite Off
 Offset -1.5, -1.5
  GpuProgramID 9639
Program "vp" {
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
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
uniform 	vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _LightColor0;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec4 in_TANGENT0;
in highp vec2 in_TEXCOORD0;
out highp vec2 vs_TEXCOORD0;
out highp vec2 vs_TEXCOORD3;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
vec4 u_xlat2;
vec3 u_xlat3;
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
float u_xlat18;
void main()
{
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat1 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat0.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat2;
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat1.wwww + u_xlat2;
    u_xlat1.xy = in_NORMAL0.yz * vec2(3.70000005, 3.70000005);
    u_xlat1.xy = in_TANGENT0.xy * vec2(7.30000019, 7.30000019) + u_xlat1.xy;
    vs_TEXCOORD3.xy = fract(u_xlat1.xy);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
    u_xlat1.xyz = in_TANGENT0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_TANGENT0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_TANGENT0.zzz + u_xlat1.xyz;
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD1.x = dot(u_xlat0.xyz, u_xlat1.xyz);
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat2.xyz = vec3(u_xlat18) * u_xlat2.xyz;
    u_xlat3.xyz = u_xlat1.zxy * u_xlat2.yzx;
    u_xlat1.xyz = u_xlat1.yzx * u_xlat2.zxy + (-u_xlat3.xyz);
    vs_TEXCOORD1.y = dot(u_xlat0.xyz, u_xlat1.xyz);
    vs_TEXCOORD1.z = dot(u_xlat0.xyz, u_xlat2.xyz);
    u_xlat16_4.x = u_xlat2.y * u_xlat2.y;
    u_xlat16_4.x = u_xlat2.x * u_xlat2.x + (-u_xlat16_4.x);
    u_xlat16_0 = u_xlat2.yzzx * u_xlat2.xyzz;
    u_xlat16_5.x = dot(unity_SHBr, u_xlat16_0);
    u_xlat16_5.y = dot(unity_SHBg, u_xlat16_0);
    u_xlat16_5.z = dot(unity_SHBb, u_xlat16_0);
    u_xlat16_4.xyz = unity_SHC.xyz * u_xlat16_4.xxx + u_xlat16_5.xyz;
    u_xlat2.w = 1.0;
    u_xlat16_5.x = dot(unity_SHAr, u_xlat2);
    u_xlat16_5.y = dot(unity_SHAg, u_xlat2);
    u_xlat16_5.z = dot(unity_SHAb, u_xlat2);
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.x = u_xlat1.x * 0.75 + 0.25;
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_5.xyz;
    u_xlat1.xyz = _LightColor0.xyz * u_xlat1.xxx + u_xlat16_4.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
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
uniform 	float _Alpha;
uniform 	float _Deep;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  vec2 vs_TEXCOORD3;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
mediump float u_xlat16_2;
bool u_xlatb2;
vec3 u_xlat3;
vec2 u_xlat4;
mediump vec3 u_xlat16_5;
vec3 u_xlat6;
mediump float u_xlat16_6;
float u_xlat7;
mediump float u_xlat16_7;
float u_xlat8;
vec2 u_xlat9;
mediump vec3 u_xlat16_9;
mediump vec3 u_xlat16_11;
vec2 u_xlat12;
mediump float u_xlat16_12;
vec2 u_xlat13;
float u_xlat15;
bool u_xlatb15;
float u_xlat18;
bool u_xlatb18;
float u_xlat21;
mediump float u_xlat16_23;
void main()
{
    u_xlat0.x = (-vs_TEXCOORD0.x) * vs_TEXCOORD0.x + 1.0;
    u_xlat0.x = max(u_xlat0.x, 0.0);
    u_xlat1.xyz = vs_TEXCOORD0.xxy * vec3(0.349999994, 1.70000005, 0.899999976) + vs_TEXCOORD3.xyx;
    u_xlat1.w = vs_TEXCOORD3.y;
    u_xlat16_6 = textureLod(_MainTex, u_xlat1.xw, 0.0).x;
    u_xlat0.x = log2(u_xlat0.x);
    u_xlat0.x = u_xlat0.x * 0.800000012;
    u_xlat0.x = exp2(u_xlat0.x);
    u_xlat6.x = u_xlat16_6 * 0.899999976 + 0.550000012;
    u_xlat0.x = u_xlat6.x * u_xlat0.x;
    u_xlat6.x = _Deep * 0.300000012 + 0.159999996;
    u_xlat16_12 = texture(_MainTex, u_xlat1.yz).x;
    u_xlat0.x = (-u_xlat0.x) * u_xlat6.x + abs(vs_TEXCOORD0.y);
    u_xlatb18 = u_xlat0.x<0.0;
    if(u_xlatb18){
        u_xlat18 = dot(vs_TEXCOORD1.xyz, vs_TEXCOORD1.xyz);
        u_xlat18 = inversesqrt(u_xlat18);
        u_xlat1.xyz = vec3(u_xlat18) * vs_TEXCOORD1.xyz;
        u_xlat18 = max(u_xlat1.z, 0.349999994);
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat18);
        u_xlat1.xy = u_xlat1.xy * vec2(0.5, 0.899999976);
        u_xlat18 = _Deep * 0.620000005 + 0.280000001;
        u_xlat2.yw = vs_TEXCOORD3.yy;
        u_xlat13.xy = vs_TEXCOORD0.xy;
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(1.40129846e-45);
        while(true){
            u_xlatb15 = 6<floatBitsToInt(u_xlat3.y);
            if(u_xlatb15){break;}
            u_xlat15 = float(floatBitsToInt(u_xlat3.y));
            u_xlat15 = u_xlat18 * u_xlat15;
            u_xlat9.y = u_xlat15 * 0.166666672;
            u_xlat4.xy = (-u_xlat1.xy) * u_xlat9.yy + vs_TEXCOORD0.xy;
            u_xlat21 = (-u_xlat4.x) * u_xlat4.x + 1.0;
            u_xlat21 = max(u_xlat21, 0.0);
            u_xlat2.x = u_xlat4.x * 0.349999994 + vs_TEXCOORD3.x;
            u_xlat16_2 = textureLod(_MainTex, u_xlat2.xy, 0.0).x;
            u_xlat21 = log2(u_xlat21);
            u_xlat21 = u_xlat21 * 0.800000012;
            u_xlat21 = exp2(u_xlat21);
            u_xlat2.x = u_xlat16_2 * 0.899999976 + 0.550000012;
            u_xlat2.x = u_xlat2.x * u_xlat21;
            u_xlat2.x = u_xlat6.x * u_xlat2.x;
            u_xlat2.x = max(u_xlat2.x, 0.00100000005);
            u_xlat2.x = abs(u_xlat4.y) / u_xlat2.x;
            u_xlat2.x = (-u_xlat2.x) * u_xlat2.x + 1.0;
            u_xlat2.x = max(u_xlat2.x, 0.0);
            u_xlat2.x = u_xlat18 * u_xlat2.x;
            u_xlatb2 = u_xlat9.y>=u_xlat2.x;
            if(u_xlatb2){
                u_xlat13.xy = u_xlat4.xy;
                u_xlat3.x = u_xlat9.y;
                break;
            }
            u_xlat9.x = intBitsToFloat(floatBitsToInt(u_xlat3.y) + 1);
            u_xlat13.xy = u_xlat4.xy;
            u_xlat3.xy = u_xlat9.yx;
        }
        u_xlat6.z = u_xlat3.x / u_xlat18;
        u_xlat6.z = clamp(u_xlat6.z, 0.0, 1.0);
        u_xlat1.xy = u_xlat13.xy * vec2(0.75, 0.5);
        u_xlat1.xy = u_xlat3.xx * vec2(0.400000006, 0.400000006) + u_xlat1.xy;
        u_xlat1.xy = u_xlat1.xy + vs_TEXCOORD3.xy;
        u_xlat16_9.xyz = texture(_MainTex, u_xlat1.xy).xyz;
        u_xlat16_5.x = u_xlat16_12 * 0.600000024 + 0.649999976;
        u_xlat16_5.xyz = u_xlat16_5.xxx * vec3(0.620000005, 0.379999995, 0.219999999);
        u_xlat16_23 = u_xlat16_12 + -0.300000012;
        u_xlat1.x = u_xlat16_23 * 0.119999997 + u_xlat3.x;
        u_xlat1.x = u_xlat1.x + -0.0500000007;
        u_xlat1.x = u_xlat1.x * 5.26315784;
        u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
        u_xlat7 = u_xlat1.x * -2.0 + 3.0;
        u_xlat1.x = u_xlat1.x * u_xlat1.x;
        u_xlat1.x = u_xlat1.x * u_xlat7;
        u_xlat3.xyz = u_xlat16_9.xyz * vec3(1.25, 1.25, 1.25) + (-u_xlat16_5.xyz);
        u_xlat3.xyz = u_xlat1.xxx * u_xlat3.xyz + u_xlat16_5.xyz;
        u_xlat1.x = (-u_xlat13.x) * u_xlat13.x + 1.0;
        u_xlat1.x = max(u_xlat1.x, 0.0);
        u_xlat2.z = u_xlat13.x * 0.349999994 + vs_TEXCOORD3.x;
        u_xlat16_7 = textureLod(_MainTex, u_xlat2.zw, 0.0).x;
        u_xlat1.x = log2(u_xlat1.x);
        u_xlat1.x = u_xlat1.x * 0.800000012;
        u_xlat1.x = exp2(u_xlat1.x);
        u_xlat7 = u_xlat16_7 * 0.899999976 + 0.550000012;
        u_xlat1.x = u_xlat7 * u_xlat1.x;
        u_xlat6.x = u_xlat6.x * u_xlat1.x;
        u_xlat6.x = max(u_xlat6.x, 0.00100000005);
        u_xlat1.xy = u_xlat13.xy * vec2(0.899999976, 0.699999988) + vs_TEXCOORD3.yx;
        u_xlat16_1.x = texture(_MainTex, u_xlat1.xy).x;
        u_xlat7 = _Deep + -0.720000029;
        u_xlat7 = u_xlat7 * 5.55555725;
        u_xlat7 = clamp(u_xlat7, 0.0, 1.0);
        u_xlat2.x = u_xlat7 * -2.0 + 3.0;
        u_xlat7 = u_xlat7 * u_xlat7;
        u_xlat7 = u_xlat7 * u_xlat2.x;
        u_xlat2.x = u_xlat6.z + -0.720000029;
        u_xlat2.x = u_xlat2.x * 7.14285803;
        u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
        u_xlat8 = u_xlat2.x * -2.0 + 3.0;
        u_xlat2.x = u_xlat2.x * u_xlat2.x;
        u_xlat2.x = u_xlat2.x * u_xlat8;
        u_xlat7 = u_xlat7 * u_xlat2.x;
        u_xlat13.x = abs(u_xlat13.x) + -0.300000012;
        u_xlat2.x = u_xlat16_1.x + -0.349999994;
        u_xlat13.x = u_xlat2.x * 0.699999988 + u_xlat13.x;
        u_xlat13.x = u_xlat13.x + -0.0599999987;
        u_xlat13.x = u_xlat13.x * -8.33333397;
        u_xlat13.x = clamp(u_xlat13.x, 0.0, 1.0);
        u_xlat8 = u_xlat13.x * -2.0 + 3.0;
        u_xlat13.x = u_xlat13.x * u_xlat13.x;
        u_xlat13.x = u_xlat13.x * u_xlat8;
        u_xlat7 = u_xlat13.x * u_xlat7;
        u_xlat6.x = abs(u_xlat13.y) / u_xlat6.x;
        u_xlat6.x = u_xlat6.x + -0.340000004;
        u_xlat6.x = u_xlat2.x * 0.800000012 + u_xlat6.x;
        u_xlat6.x = u_xlat6.x + -0.0799999982;
        u_xlat6.x = u_xlat6.x * -6.25;
        u_xlat6.x = clamp(u_xlat6.x, 0.0, 1.0);
        u_xlat13.x = u_xlat6.x * -2.0 + 3.0;
        u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
        u_xlat6.x = u_xlat6.x * u_xlat13.x;
        u_xlat6.x = u_xlat6.x * u_xlat7;
        u_xlat1.x = u_xlat16_1.x * 0.899999976 + 0.449999988;
        u_xlat7 = u_xlat6.x * 0.75;
        u_xlat1.xzw = u_xlat1.xxx * vec3(0.660000026, 0.519999981, 0.360000014) + (-u_xlat3.xyz);
        u_xlat1.xyz = vec3(u_xlat7) * u_xlat1.xzw + u_xlat3.xyz;
        u_xlat6.x = (-u_xlat6.x) * 0.600000024 + 1.0;
        u_xlat6.x = u_xlat6.x * u_xlat6.z;
        u_xlat6.x = u_xlat6.x * -0.699999988 + 1.0;
        u_xlat1.xyz = u_xlat6.xxx * u_xlat1.xyz;
        u_xlat16_1.xyz = u_xlat1.xyz;
        u_xlat6.x = 1.0;
    } else {
        u_xlat2.xy = vs_TEXCOORD0.xy * vec2(1.01999998, 1.04999995);
        u_xlat18 = dot(u_xlat2.xy, u_xlat2.xy);
        u_xlat18 = sqrt(u_xlat18);
        u_xlat18 = (-u_xlat18) + 1.0;
        u_xlat18 = max(u_xlat18, 0.0);
        u_xlat16_5.xyz = vec3(u_xlat16_12) + vec3(-0.349999994, 0.699999988, 0.600000024);
        u_xlat16_11.xz = u_xlat16_5.yy * vec2(0.25999999, 0.0120000001);
        u_xlat12.x = u_xlat16_5.x * 0.550000012 + u_xlat18;
        u_xlat12.x = u_xlat12.x + -0.0199999996;
        u_xlat12.x = u_xlat12.x * 2.08333349;
        u_xlat12.x = clamp(u_xlat12.x, 0.0, 1.0);
        u_xlat18 = u_xlat12.x * -2.0 + 3.0;
        u_xlat12.x = u_xlat12.x * u_xlat12.x;
        u_xlat12.x = u_xlat12.x * u_xlat18;
        u_xlat18 = (-u_xlat0.x) * 1.89999998 + 1.20000005;
        u_xlat18 = clamp(u_xlat18, 0.0, 1.0);
        u_xlat0.z = u_xlat18 * u_xlat12.x;
        u_xlat0.x = u_xlat0.x + -0.075000003;
        u_xlat0.x = u_xlat0.x * -13.333333;
        u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
        u_xlat18 = u_xlat0.x * -2.0 + 3.0;
        u_xlat0.x = u_xlat0.x * u_xlat0.x;
        u_xlat0.x = u_xlat0.x * u_xlat18;
        u_xlat12.xy = u_xlat0.zx * vec2(0.850000024, 0.850000024);
        u_xlat2.xyz = u_xlat16_5.zzz * vec3(0.550000012, 0.200000003, 0.129999995) + (-u_xlat16_11.xzz);
        u_xlat1.xyz = u_xlat12.yyy * u_xlat2.xyz + u_xlat16_11.xzz;
        u_xlat6.x = max(u_xlat0.x, u_xlat12.x);
        u_xlat16_1.xyz = u_xlat1.xyz;
    }
    SV_Target0.xyz = u_xlat16_1.xyz * vs_TEXCOORD2.xyz;
    u_xlat0.x = u_xlat6.x * _Alpha;
    u_xlat0.x = u_xlat0.x * _Fade;
    SV_Target0.w = u_xlat0.x;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
"// 8647 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" }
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
uniform 	vec4 _WorldSpaceLightPos0;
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
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixInvV[8];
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
in highp vec4 in_TANGENT0;
in highp vec2 in_TEXCOORD0;
out highp vec2 vs_TEXCOORD0;
out highp vec2 vs_TEXCOORD3;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
vec4 u_xlat2;
vec3 u_xlat3;
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
float u_xlat18;
int u_xlati18;
uint u_xlatu18;
void main()
{
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat1 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlati18 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati18] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 2)] * u_xlat1.zzzz + u_xlat2;
    gl_Position = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 3)] * u_xlat1.wwww + u_xlat2;
    u_xlat1.xy = in_NORMAL0.yz * vec2(3.70000005, 3.70000005);
    u_xlat1.xy = in_TANGENT0.xy * vec2(7.30000019, 7.30000019) + u_xlat1.xy;
    vs_TEXCOORD3.xy = fract(u_xlat1.xy);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
    u_xlatu18 = gl_ViewID_OVR;
    u_xlat0.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu18)].xyz;
    u_xlat1.xyz = in_TANGENT0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_TANGENT0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_TANGENT0.zzz + u_xlat1.xyz;
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD1.x = dot(u_xlat0.xyz, u_xlat1.xyz);
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat2.xyz = vec3(u_xlat18) * u_xlat2.xyz;
    u_xlat3.xyz = u_xlat1.zxy * u_xlat2.yzx;
    u_xlat1.xyz = u_xlat1.yzx * u_xlat2.zxy + (-u_xlat3.xyz);
    vs_TEXCOORD1.y = dot(u_xlat0.xyz, u_xlat1.xyz);
    vs_TEXCOORD1.z = dot(u_xlat0.xyz, u_xlat2.xyz);
    u_xlat16_4.x = u_xlat2.y * u_xlat2.y;
    u_xlat16_4.x = u_xlat2.x * u_xlat2.x + (-u_xlat16_4.x);
    u_xlat16_0 = u_xlat2.yzzx * u_xlat2.xyzz;
    u_xlat16_5.x = dot(unity_SHBr, u_xlat16_0);
    u_xlat16_5.y = dot(unity_SHBg, u_xlat16_0);
    u_xlat16_5.z = dot(unity_SHBb, u_xlat16_0);
    u_xlat16_4.xyz = unity_SHC.xyz * u_xlat16_4.xxx + u_xlat16_5.xyz;
    u_xlat2.w = 1.0;
    u_xlat16_5.x = dot(unity_SHAr, u_xlat2);
    u_xlat16_5.y = dot(unity_SHAg, u_xlat2);
    u_xlat16_5.z = dot(unity_SHAb, u_xlat2);
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.x = u_xlat1.x * 0.75 + 0.25;
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_5.xyz;
    u_xlat1.xyz = _LightColor0.xyz * u_xlat1.xxx + u_xlat16_4.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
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
uniform 	float _Alpha;
uniform 	float _Deep;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  vec2 vs_TEXCOORD3;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
mediump float u_xlat16_2;
bool u_xlatb2;
vec3 u_xlat3;
vec2 u_xlat4;
mediump vec3 u_xlat16_5;
vec3 u_xlat6;
mediump float u_xlat16_6;
float u_xlat7;
mediump float u_xlat16_7;
float u_xlat8;
vec2 u_xlat9;
mediump vec3 u_xlat16_9;
mediump vec3 u_xlat16_11;
vec2 u_xlat12;
mediump float u_xlat16_12;
vec2 u_xlat13;
float u_xlat15;
bool u_xlatb15;
float u_xlat18;
bool u_xlatb18;
float u_xlat21;
mediump float u_xlat16_23;
void main()
{
    u_xlat0.x = (-vs_TEXCOORD0.x) * vs_TEXCOORD0.x + 1.0;
    u_xlat0.x = max(u_xlat0.x, 0.0);
    u_xlat1.xyz = vs_TEXCOORD0.xxy * vec3(0.349999994, 1.70000005, 0.899999976) + vs_TEXCOORD3.xyx;
    u_xlat1.w = vs_TEXCOORD3.y;
    u_xlat16_6 = textureLod(_MainTex, u_xlat1.xw, 0.0).x;
    u_xlat0.x = log2(u_xlat0.x);
    u_xlat0.x = u_xlat0.x * 0.800000012;
    u_xlat0.x = exp2(u_xlat0.x);
    u_xlat6.x = u_xlat16_6 * 0.899999976 + 0.550000012;
    u_xlat0.x = u_xlat6.x * u_xlat0.x;
    u_xlat6.x = _Deep * 0.300000012 + 0.159999996;
    u_xlat16_12 = texture(_MainTex, u_xlat1.yz).x;
    u_xlat0.x = (-u_xlat0.x) * u_xlat6.x + abs(vs_TEXCOORD0.y);
    u_xlatb18 = u_xlat0.x<0.0;
    if(u_xlatb18){
        u_xlat18 = dot(vs_TEXCOORD1.xyz, vs_TEXCOORD1.xyz);
        u_xlat18 = inversesqrt(u_xlat18);
        u_xlat1.xyz = vec3(u_xlat18) * vs_TEXCOORD1.xyz;
        u_xlat18 = max(u_xlat1.z, 0.349999994);
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat18);
        u_xlat1.xy = u_xlat1.xy * vec2(0.5, 0.899999976);
        u_xlat18 = _Deep * 0.620000005 + 0.280000001;
        u_xlat2.yw = vs_TEXCOORD3.yy;
        u_xlat13.xy = vs_TEXCOORD0.xy;
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(1.40129846e-45);
        while(true){
            u_xlatb15 = 6<floatBitsToInt(u_xlat3.y);
            if(u_xlatb15){break;}
            u_xlat15 = float(floatBitsToInt(u_xlat3.y));
            u_xlat15 = u_xlat18 * u_xlat15;
            u_xlat9.y = u_xlat15 * 0.166666672;
            u_xlat4.xy = (-u_xlat1.xy) * u_xlat9.yy + vs_TEXCOORD0.xy;
            u_xlat21 = (-u_xlat4.x) * u_xlat4.x + 1.0;
            u_xlat21 = max(u_xlat21, 0.0);
            u_xlat2.x = u_xlat4.x * 0.349999994 + vs_TEXCOORD3.x;
            u_xlat16_2 = textureLod(_MainTex, u_xlat2.xy, 0.0).x;
            u_xlat21 = log2(u_xlat21);
            u_xlat21 = u_xlat21 * 0.800000012;
            u_xlat21 = exp2(u_xlat21);
            u_xlat2.x = u_xlat16_2 * 0.899999976 + 0.550000012;
            u_xlat2.x = u_xlat2.x * u_xlat21;
            u_xlat2.x = u_xlat6.x * u_xlat2.x;
            u_xlat2.x = max(u_xlat2.x, 0.00100000005);
            u_xlat2.x = abs(u_xlat4.y) / u_xlat2.x;
            u_xlat2.x = (-u_xlat2.x) * u_xlat2.x + 1.0;
            u_xlat2.x = max(u_xlat2.x, 0.0);
            u_xlat2.x = u_xlat18 * u_xlat2.x;
            u_xlatb2 = u_xlat9.y>=u_xlat2.x;
            if(u_xlatb2){
                u_xlat13.xy = u_xlat4.xy;
                u_xlat3.x = u_xlat9.y;
                break;
            }
            u_xlat9.x = intBitsToFloat(floatBitsToInt(u_xlat3.y) + 1);
            u_xlat13.xy = u_xlat4.xy;
            u_xlat3.xy = u_xlat9.yx;
        }
        u_xlat6.z = u_xlat3.x / u_xlat18;
        u_xlat6.z = clamp(u_xlat6.z, 0.0, 1.0);
        u_xlat1.xy = u_xlat13.xy * vec2(0.75, 0.5);
        u_xlat1.xy = u_xlat3.xx * vec2(0.400000006, 0.400000006) + u_xlat1.xy;
        u_xlat1.xy = u_xlat1.xy + vs_TEXCOORD3.xy;
        u_xlat16_9.xyz = texture(_MainTex, u_xlat1.xy).xyz;
        u_xlat16_5.x = u_xlat16_12 * 0.600000024 + 0.649999976;
        u_xlat16_5.xyz = u_xlat16_5.xxx * vec3(0.620000005, 0.379999995, 0.219999999);
        u_xlat16_23 = u_xlat16_12 + -0.300000012;
        u_xlat1.x = u_xlat16_23 * 0.119999997 + u_xlat3.x;
        u_xlat1.x = u_xlat1.x + -0.0500000007;
        u_xlat1.x = u_xlat1.x * 5.26315784;
        u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
        u_xlat7 = u_xlat1.x * -2.0 + 3.0;
        u_xlat1.x = u_xlat1.x * u_xlat1.x;
        u_xlat1.x = u_xlat1.x * u_xlat7;
        u_xlat3.xyz = u_xlat16_9.xyz * vec3(1.25, 1.25, 1.25) + (-u_xlat16_5.xyz);
        u_xlat3.xyz = u_xlat1.xxx * u_xlat3.xyz + u_xlat16_5.xyz;
        u_xlat1.x = (-u_xlat13.x) * u_xlat13.x + 1.0;
        u_xlat1.x = max(u_xlat1.x, 0.0);
        u_xlat2.z = u_xlat13.x * 0.349999994 + vs_TEXCOORD3.x;
        u_xlat16_7 = textureLod(_MainTex, u_xlat2.zw, 0.0).x;
        u_xlat1.x = log2(u_xlat1.x);
        u_xlat1.x = u_xlat1.x * 0.800000012;
        u_xlat1.x = exp2(u_xlat1.x);
        u_xlat7 = u_xlat16_7 * 0.899999976 + 0.550000012;
        u_xlat1.x = u_xlat7 * u_xlat1.x;
        u_xlat6.x = u_xlat6.x * u_xlat1.x;
        u_xlat6.x = max(u_xlat6.x, 0.00100000005);
        u_xlat1.xy = u_xlat13.xy * vec2(0.899999976, 0.699999988) + vs_TEXCOORD3.yx;
        u_xlat16_1.x = texture(_MainTex, u_xlat1.xy).x;
        u_xlat7 = _Deep + -0.720000029;
        u_xlat7 = u_xlat7 * 5.55555725;
        u_xlat7 = clamp(u_xlat7, 0.0, 1.0);
        u_xlat2.x = u_xlat7 * -2.0 + 3.0;
        u_xlat7 = u_xlat7 * u_xlat7;
        u_xlat7 = u_xlat7 * u_xlat2.x;
        u_xlat2.x = u_xlat6.z + -0.720000029;
        u_xlat2.x = u_xlat2.x * 7.14285803;
        u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
        u_xlat8 = u_xlat2.x * -2.0 + 3.0;
        u_xlat2.x = u_xlat2.x * u_xlat2.x;
        u_xlat2.x = u_xlat2.x * u_xlat8;
        u_xlat7 = u_xlat7 * u_xlat2.x;
        u_xlat13.x = abs(u_xlat13.x) + -0.300000012;
        u_xlat2.x = u_xlat16_1.x + -0.349999994;
        u_xlat13.x = u_xlat2.x * 0.699999988 + u_xlat13.x;
        u_xlat13.x = u_xlat13.x + -0.0599999987;
        u_xlat13.x = u_xlat13.x * -8.33333397;
        u_xlat13.x = clamp(u_xlat13.x, 0.0, 1.0);
        u_xlat8 = u_xlat13.x * -2.0 + 3.0;
        u_xlat13.x = u_xlat13.x * u_xlat13.x;
        u_xlat13.x = u_xlat13.x * u_xlat8;
        u_xlat7 = u_xlat13.x * u_xlat7;
        u_xlat6.x = abs(u_xlat13.y) / u_xlat6.x;
        u_xlat6.x = u_xlat6.x + -0.340000004;
        u_xlat6.x = u_xlat2.x * 0.800000012 + u_xlat6.x;
        u_xlat6.x = u_xlat6.x + -0.0799999982;
        u_xlat6.x = u_xlat6.x * -6.25;
        u_xlat6.x = clamp(u_xlat6.x, 0.0, 1.0);
        u_xlat13.x = u_xlat6.x * -2.0 + 3.0;
        u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
        u_xlat6.x = u_xlat6.x * u_xlat13.x;
        u_xlat6.x = u_xlat6.x * u_xlat7;
        u_xlat1.x = u_xlat16_1.x * 0.899999976 + 0.449999988;
        u_xlat7 = u_xlat6.x * 0.75;
        u_xlat1.xzw = u_xlat1.xxx * vec3(0.660000026, 0.519999981, 0.360000014) + (-u_xlat3.xyz);
        u_xlat1.xyz = vec3(u_xlat7) * u_xlat1.xzw + u_xlat3.xyz;
        u_xlat6.x = (-u_xlat6.x) * 0.600000024 + 1.0;
        u_xlat6.x = u_xlat6.x * u_xlat6.z;
        u_xlat6.x = u_xlat6.x * -0.699999988 + 1.0;
        u_xlat1.xyz = u_xlat6.xxx * u_xlat1.xyz;
        u_xlat16_1.xyz = u_xlat1.xyz;
        u_xlat6.x = 1.0;
    } else {
        u_xlat2.xy = vs_TEXCOORD0.xy * vec2(1.01999998, 1.04999995);
        u_xlat18 = dot(u_xlat2.xy, u_xlat2.xy);
        u_xlat18 = sqrt(u_xlat18);
        u_xlat18 = (-u_xlat18) + 1.0;
        u_xlat18 = max(u_xlat18, 0.0);
        u_xlat16_5.xyz = vec3(u_xlat16_12) + vec3(-0.349999994, 0.699999988, 0.600000024);
        u_xlat16_11.xz = u_xlat16_5.yy * vec2(0.25999999, 0.0120000001);
        u_xlat12.x = u_xlat16_5.x * 0.550000012 + u_xlat18;
        u_xlat12.x = u_xlat12.x + -0.0199999996;
        u_xlat12.x = u_xlat12.x * 2.08333349;
        u_xlat12.x = clamp(u_xlat12.x, 0.0, 1.0);
        u_xlat18 = u_xlat12.x * -2.0 + 3.0;
        u_xlat12.x = u_xlat12.x * u_xlat12.x;
        u_xlat12.x = u_xlat12.x * u_xlat18;
        u_xlat18 = (-u_xlat0.x) * 1.89999998 + 1.20000005;
        u_xlat18 = clamp(u_xlat18, 0.0, 1.0);
        u_xlat0.z = u_xlat18 * u_xlat12.x;
        u_xlat0.x = u_xlat0.x + -0.075000003;
        u_xlat0.x = u_xlat0.x * -13.333333;
        u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
        u_xlat18 = u_xlat0.x * -2.0 + 3.0;
        u_xlat0.x = u_xlat0.x * u_xlat0.x;
        u_xlat0.x = u_xlat0.x * u_xlat18;
        u_xlat12.xy = u_xlat0.zx * vec2(0.850000024, 0.850000024);
        u_xlat2.xyz = u_xlat16_5.zzz * vec3(0.550000012, 0.200000003, 0.129999995) + (-u_xlat16_11.xzz);
        u_xlat1.xyz = u_xlat12.yyy * u_xlat2.xyz + u_xlat16_11.xzz;
        u_xlat6.x = max(u_xlat0.x, u_xlat12.x);
        u_xlat16_1.xyz = u_xlat1.xyz;
    }
    SV_Target0.xyz = u_xlat16_1.xyz * vs_TEXCOORD2.xyz;
    u_xlat0.x = u_xlat6.x * _Alpha;
    u_xlat0.x = u_xlat0.x * _Fade;
    SV_Target0.w = u_xlat0.x;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" }
"// 8943 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" }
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
uniform 	vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec4 in_TANGENT0;
in highp vec2 in_TEXCOORD0;
out highp vec2 vs_TEXCOORD0;
out highp vec2 vs_TEXCOORD3;
out highp vec3 vs_TEXCOORD1;
out highp float vs_TEXCOORD4;
out mediump vec3 vs_TEXCOORD2;
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
vec4 u_xlat2;
vec3 u_xlat3;
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
float u_xlat18;
void main()
{
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat1 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat0.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat2;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat1.wwww + u_xlat2;
    gl_Position = u_xlat1;
    u_xlat18 = u_xlat1.z * unity_FogParams.x;
    u_xlat18 = u_xlat18 * (-u_xlat18);
    vs_TEXCOORD4 = exp2(u_xlat18);
    u_xlat1.xy = in_NORMAL0.yz * vec2(3.70000005, 3.70000005);
    u_xlat1.xy = in_TANGENT0.xy * vec2(7.30000019, 7.30000019) + u_xlat1.xy;
    vs_TEXCOORD3.xy = fract(u_xlat1.xy);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
    u_xlat1.xyz = in_TANGENT0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_TANGENT0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_TANGENT0.zzz + u_xlat1.xyz;
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD1.x = dot(u_xlat0.xyz, u_xlat1.xyz);
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat2.xyz = vec3(u_xlat18) * u_xlat2.xyz;
    u_xlat3.xyz = u_xlat1.zxy * u_xlat2.yzx;
    u_xlat1.xyz = u_xlat1.yzx * u_xlat2.zxy + (-u_xlat3.xyz);
    vs_TEXCOORD1.y = dot(u_xlat0.xyz, u_xlat1.xyz);
    vs_TEXCOORD1.z = dot(u_xlat0.xyz, u_xlat2.xyz);
    u_xlat16_4.x = u_xlat2.y * u_xlat2.y;
    u_xlat16_4.x = u_xlat2.x * u_xlat2.x + (-u_xlat16_4.x);
    u_xlat16_0 = u_xlat2.yzzx * u_xlat2.xyzz;
    u_xlat16_5.x = dot(unity_SHBr, u_xlat16_0);
    u_xlat16_5.y = dot(unity_SHBg, u_xlat16_0);
    u_xlat16_5.z = dot(unity_SHBb, u_xlat16_0);
    u_xlat16_4.xyz = unity_SHC.xyz * u_xlat16_4.xxx + u_xlat16_5.xyz;
    u_xlat2.w = 1.0;
    u_xlat16_5.x = dot(unity_SHAr, u_xlat2);
    u_xlat16_5.y = dot(unity_SHAg, u_xlat2);
    u_xlat16_5.z = dot(unity_SHAb, u_xlat2);
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.x = u_xlat1.x * 0.75 + 0.25;
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_5.xyz;
    u_xlat1.xyz = _LightColor0.xyz * u_xlat1.xxx + u_xlat16_4.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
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
uniform 	mediump vec4 unity_FogColor;
uniform 	float _Alpha;
uniform 	float _Deep;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  vec2 vs_TEXCOORD3;
in highp  vec3 vs_TEXCOORD1;
in highp  float vs_TEXCOORD4;
in mediump  vec3 vs_TEXCOORD2;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
mediump float u_xlat16_2;
bool u_xlatb2;
vec3 u_xlat3;
vec2 u_xlat4;
mediump vec3 u_xlat16_5;
vec3 u_xlat6;
mediump float u_xlat16_6;
float u_xlat7;
mediump float u_xlat16_7;
vec3 u_xlat8;
vec2 u_xlat9;
mediump vec3 u_xlat16_9;
mediump vec3 u_xlat16_11;
vec2 u_xlat12;
mediump float u_xlat16_12;
vec2 u_xlat13;
float u_xlat15;
bool u_xlatb15;
float u_xlat18;
bool u_xlatb18;
float u_xlat21;
mediump float u_xlat16_23;
void main()
{
    u_xlat0.x = (-vs_TEXCOORD0.x) * vs_TEXCOORD0.x + 1.0;
    u_xlat0.x = max(u_xlat0.x, 0.0);
    u_xlat1.xyz = vs_TEXCOORD0.xxy * vec3(0.349999994, 1.70000005, 0.899999976) + vs_TEXCOORD3.xyx;
    u_xlat1.w = vs_TEXCOORD3.y;
    u_xlat16_6 = textureLod(_MainTex, u_xlat1.xw, 0.0).x;
    u_xlat0.x = log2(u_xlat0.x);
    u_xlat0.x = u_xlat0.x * 0.800000012;
    u_xlat0.x = exp2(u_xlat0.x);
    u_xlat6.x = u_xlat16_6 * 0.899999976 + 0.550000012;
    u_xlat0.x = u_xlat6.x * u_xlat0.x;
    u_xlat6.x = _Deep * 0.300000012 + 0.159999996;
    u_xlat16_12 = texture(_MainTex, u_xlat1.yz).x;
    u_xlat0.x = (-u_xlat0.x) * u_xlat6.x + abs(vs_TEXCOORD0.y);
    u_xlatb18 = u_xlat0.x<0.0;
    if(u_xlatb18){
        u_xlat18 = dot(vs_TEXCOORD1.xyz, vs_TEXCOORD1.xyz);
        u_xlat18 = inversesqrt(u_xlat18);
        u_xlat1.xyz = vec3(u_xlat18) * vs_TEXCOORD1.xyz;
        u_xlat18 = max(u_xlat1.z, 0.349999994);
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat18);
        u_xlat1.xy = u_xlat1.xy * vec2(0.5, 0.899999976);
        u_xlat18 = _Deep * 0.620000005 + 0.280000001;
        u_xlat2.yw = vs_TEXCOORD3.yy;
        u_xlat13.xy = vs_TEXCOORD0.xy;
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(1.40129846e-45);
        while(true){
            u_xlatb15 = 6<floatBitsToInt(u_xlat3.y);
            if(u_xlatb15){break;}
            u_xlat15 = float(floatBitsToInt(u_xlat3.y));
            u_xlat15 = u_xlat18 * u_xlat15;
            u_xlat9.y = u_xlat15 * 0.166666672;
            u_xlat4.xy = (-u_xlat1.xy) * u_xlat9.yy + vs_TEXCOORD0.xy;
            u_xlat21 = (-u_xlat4.x) * u_xlat4.x + 1.0;
            u_xlat21 = max(u_xlat21, 0.0);
            u_xlat2.x = u_xlat4.x * 0.349999994 + vs_TEXCOORD3.x;
            u_xlat16_2 = textureLod(_MainTex, u_xlat2.xy, 0.0).x;
            u_xlat21 = log2(u_xlat21);
            u_xlat21 = u_xlat21 * 0.800000012;
            u_xlat21 = exp2(u_xlat21);
            u_xlat2.x = u_xlat16_2 * 0.899999976 + 0.550000012;
            u_xlat2.x = u_xlat2.x * u_xlat21;
            u_xlat2.x = u_xlat6.x * u_xlat2.x;
            u_xlat2.x = max(u_xlat2.x, 0.00100000005);
            u_xlat2.x = abs(u_xlat4.y) / u_xlat2.x;
            u_xlat2.x = (-u_xlat2.x) * u_xlat2.x + 1.0;
            u_xlat2.x = max(u_xlat2.x, 0.0);
            u_xlat2.x = u_xlat18 * u_xlat2.x;
            u_xlatb2 = u_xlat9.y>=u_xlat2.x;
            if(u_xlatb2){
                u_xlat13.xy = u_xlat4.xy;
                u_xlat3.x = u_xlat9.y;
                break;
            }
            u_xlat9.x = intBitsToFloat(floatBitsToInt(u_xlat3.y) + 1);
            u_xlat13.xy = u_xlat4.xy;
            u_xlat3.xy = u_xlat9.yx;
        }
        u_xlat6.z = u_xlat3.x / u_xlat18;
        u_xlat6.z = clamp(u_xlat6.z, 0.0, 1.0);
        u_xlat1.xy = u_xlat13.xy * vec2(0.75, 0.5);
        u_xlat1.xy = u_xlat3.xx * vec2(0.400000006, 0.400000006) + u_xlat1.xy;
        u_xlat1.xy = u_xlat1.xy + vs_TEXCOORD3.xy;
        u_xlat16_9.xyz = texture(_MainTex, u_xlat1.xy).xyz;
        u_xlat16_5.x = u_xlat16_12 * 0.600000024 + 0.649999976;
        u_xlat16_5.xyz = u_xlat16_5.xxx * vec3(0.620000005, 0.379999995, 0.219999999);
        u_xlat16_23 = u_xlat16_12 + -0.300000012;
        u_xlat1.x = u_xlat16_23 * 0.119999997 + u_xlat3.x;
        u_xlat1.x = u_xlat1.x + -0.0500000007;
        u_xlat1.x = u_xlat1.x * 5.26315784;
        u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
        u_xlat7 = u_xlat1.x * -2.0 + 3.0;
        u_xlat1.x = u_xlat1.x * u_xlat1.x;
        u_xlat1.x = u_xlat1.x * u_xlat7;
        u_xlat3.xyz = u_xlat16_9.xyz * vec3(1.25, 1.25, 1.25) + (-u_xlat16_5.xyz);
        u_xlat3.xyz = u_xlat1.xxx * u_xlat3.xyz + u_xlat16_5.xyz;
        u_xlat1.x = (-u_xlat13.x) * u_xlat13.x + 1.0;
        u_xlat1.x = max(u_xlat1.x, 0.0);
        u_xlat2.z = u_xlat13.x * 0.349999994 + vs_TEXCOORD3.x;
        u_xlat16_7 = textureLod(_MainTex, u_xlat2.zw, 0.0).x;
        u_xlat1.x = log2(u_xlat1.x);
        u_xlat1.x = u_xlat1.x * 0.800000012;
        u_xlat1.x = exp2(u_xlat1.x);
        u_xlat7 = u_xlat16_7 * 0.899999976 + 0.550000012;
        u_xlat1.x = u_xlat7 * u_xlat1.x;
        u_xlat6.x = u_xlat6.x * u_xlat1.x;
        u_xlat6.x = max(u_xlat6.x, 0.00100000005);
        u_xlat1.xy = u_xlat13.xy * vec2(0.899999976, 0.699999988) + vs_TEXCOORD3.yx;
        u_xlat16_1.x = texture(_MainTex, u_xlat1.xy).x;
        u_xlat7 = _Deep + -0.720000029;
        u_xlat7 = u_xlat7 * 5.55555725;
        u_xlat7 = clamp(u_xlat7, 0.0, 1.0);
        u_xlat2.x = u_xlat7 * -2.0 + 3.0;
        u_xlat7 = u_xlat7 * u_xlat7;
        u_xlat7 = u_xlat7 * u_xlat2.x;
        u_xlat2.x = u_xlat6.z + -0.720000029;
        u_xlat2.x = u_xlat2.x * 7.14285803;
        u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
        u_xlat8.x = u_xlat2.x * -2.0 + 3.0;
        u_xlat2.x = u_xlat2.x * u_xlat2.x;
        u_xlat2.x = u_xlat2.x * u_xlat8.x;
        u_xlat7 = u_xlat7 * u_xlat2.x;
        u_xlat13.x = abs(u_xlat13.x) + -0.300000012;
        u_xlat2.x = u_xlat16_1.x + -0.349999994;
        u_xlat13.x = u_xlat2.x * 0.699999988 + u_xlat13.x;
        u_xlat13.x = u_xlat13.x + -0.0599999987;
        u_xlat13.x = u_xlat13.x * -8.33333397;
        u_xlat13.x = clamp(u_xlat13.x, 0.0, 1.0);
        u_xlat8.x = u_xlat13.x * -2.0 + 3.0;
        u_xlat13.x = u_xlat13.x * u_xlat13.x;
        u_xlat13.x = u_xlat13.x * u_xlat8.x;
        u_xlat7 = u_xlat13.x * u_xlat7;
        u_xlat6.x = abs(u_xlat13.y) / u_xlat6.x;
        u_xlat6.x = u_xlat6.x + -0.340000004;
        u_xlat6.x = u_xlat2.x * 0.800000012 + u_xlat6.x;
        u_xlat6.x = u_xlat6.x + -0.0799999982;
        u_xlat6.x = u_xlat6.x * -6.25;
        u_xlat6.x = clamp(u_xlat6.x, 0.0, 1.0);
        u_xlat13.x = u_xlat6.x * -2.0 + 3.0;
        u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
        u_xlat6.x = u_xlat6.x * u_xlat13.x;
        u_xlat6.x = u_xlat6.x * u_xlat7;
        u_xlat1.x = u_xlat16_1.x * 0.899999976 + 0.449999988;
        u_xlat7 = u_xlat6.x * 0.75;
        u_xlat1.xzw = u_xlat1.xxx * vec3(0.660000026, 0.519999981, 0.360000014) + (-u_xlat3.xyz);
        u_xlat1.xyz = vec3(u_xlat7) * u_xlat1.xzw + u_xlat3.xyz;
        u_xlat6.x = (-u_xlat6.x) * 0.600000024 + 1.0;
        u_xlat6.x = u_xlat6.x * u_xlat6.z;
        u_xlat6.x = u_xlat6.x * -0.699999988 + 1.0;
        u_xlat1.xyz = u_xlat6.xxx * u_xlat1.xyz;
        u_xlat16_1.xyz = u_xlat1.xyz;
        u_xlat6.x = 1.0;
    } else {
        u_xlat2.xy = vs_TEXCOORD0.xy * vec2(1.01999998, 1.04999995);
        u_xlat18 = dot(u_xlat2.xy, u_xlat2.xy);
        u_xlat18 = sqrt(u_xlat18);
        u_xlat18 = (-u_xlat18) + 1.0;
        u_xlat18 = max(u_xlat18, 0.0);
        u_xlat16_5.xyz = vec3(u_xlat16_12) + vec3(-0.349999994, 0.699999988, 0.600000024);
        u_xlat16_11.xz = u_xlat16_5.yy * vec2(0.25999999, 0.0120000001);
        u_xlat12.x = u_xlat16_5.x * 0.550000012 + u_xlat18;
        u_xlat12.x = u_xlat12.x + -0.0199999996;
        u_xlat12.x = u_xlat12.x * 2.08333349;
        u_xlat12.x = clamp(u_xlat12.x, 0.0, 1.0);
        u_xlat18 = u_xlat12.x * -2.0 + 3.0;
        u_xlat12.x = u_xlat12.x * u_xlat12.x;
        u_xlat12.x = u_xlat12.x * u_xlat18;
        u_xlat18 = (-u_xlat0.x) * 1.89999998 + 1.20000005;
        u_xlat18 = clamp(u_xlat18, 0.0, 1.0);
        u_xlat0.z = u_xlat18 * u_xlat12.x;
        u_xlat0.x = u_xlat0.x + -0.075000003;
        u_xlat0.x = u_xlat0.x * -13.333333;
        u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
        u_xlat18 = u_xlat0.x * -2.0 + 3.0;
        u_xlat0.x = u_xlat0.x * u_xlat0.x;
        u_xlat0.x = u_xlat0.x * u_xlat18;
        u_xlat12.xy = u_xlat0.zx * vec2(0.850000024, 0.850000024);
        u_xlat2.xyz = u_xlat16_5.zzz * vec3(0.550000012, 0.200000003, 0.129999995) + (-u_xlat16_11.xzz);
        u_xlat1.xyz = u_xlat12.yyy * u_xlat2.xyz + u_xlat16_11.xzz;
        u_xlat6.x = max(u_xlat0.x, u_xlat12.x);
        u_xlat16_1.xyz = u_xlat1.xyz;
    }
    u_xlat0.x = u_xlat6.x * _Alpha;
    u_xlat0.w = u_xlat0.x * _Fade;
    u_xlat2.x = vs_TEXCOORD4;
    u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
    u_xlat8.xyz = u_xlat16_1.xyz * vs_TEXCOORD2.xyz + (-unity_FogColor.xyz);
    u_xlat0.xyz = u_xlat2.xxx * u_xlat8.xyz + unity_FogColor.xyz;
    SV_Target0 = u_xlat0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" }
"// 9045 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" "STEREO_MULTIVIEW_ON" }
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
uniform 	vec4 _WorldSpaceLightPos0;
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
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixInvV[8];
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
in highp vec4 in_TANGENT0;
in highp vec2 in_TEXCOORD0;
out highp vec2 vs_TEXCOORD0;
out highp vec2 vs_TEXCOORD3;
out highp vec3 vs_TEXCOORD1;
out highp float vs_TEXCOORD4;
out mediump vec3 vs_TEXCOORD2;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
vec4 u_xlat2;
vec3 u_xlat3;
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
float u_xlat18;
int u_xlati18;
uint u_xlatu18;
void main()
{
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat1 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlati18 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati18] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 2)] * u_xlat1.zzzz + u_xlat2;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati18 + 3)] * u_xlat1.wwww + u_xlat2;
    gl_Position = u_xlat1;
    u_xlat18 = u_xlat1.z * unity_FogParams.x;
    u_xlat18 = u_xlat18 * (-u_xlat18);
    vs_TEXCOORD4 = exp2(u_xlat18);
    u_xlat1.xy = in_NORMAL0.yz * vec2(3.70000005, 3.70000005);
    u_xlat1.xy = in_TANGENT0.xy * vec2(7.30000019, 7.30000019) + u_xlat1.xy;
    vs_TEXCOORD3.xy = fract(u_xlat1.xy);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
    u_xlatu18 = gl_ViewID_OVR;
    u_xlat0.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu18)].xyz;
    u_xlat1.xyz = in_TANGENT0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_TANGENT0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_TANGENT0.zzz + u_xlat1.xyz;
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD1.x = dot(u_xlat0.xyz, u_xlat1.xyz);
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat2.xyz = vec3(u_xlat18) * u_xlat2.xyz;
    u_xlat3.xyz = u_xlat1.zxy * u_xlat2.yzx;
    u_xlat1.xyz = u_xlat1.yzx * u_xlat2.zxy + (-u_xlat3.xyz);
    vs_TEXCOORD1.y = dot(u_xlat0.xyz, u_xlat1.xyz);
    vs_TEXCOORD1.z = dot(u_xlat0.xyz, u_xlat2.xyz);
    u_xlat16_4.x = u_xlat2.y * u_xlat2.y;
    u_xlat16_4.x = u_xlat2.x * u_xlat2.x + (-u_xlat16_4.x);
    u_xlat16_0 = u_xlat2.yzzx * u_xlat2.xyzz;
    u_xlat16_5.x = dot(unity_SHBr, u_xlat16_0);
    u_xlat16_5.y = dot(unity_SHBg, u_xlat16_0);
    u_xlat16_5.z = dot(unity_SHBb, u_xlat16_0);
    u_xlat16_4.xyz = unity_SHC.xyz * u_xlat16_4.xxx + u_xlat16_5.xyz;
    u_xlat2.w = 1.0;
    u_xlat16_5.x = dot(unity_SHAr, u_xlat2);
    u_xlat16_5.y = dot(unity_SHAg, u_xlat2);
    u_xlat16_5.z = dot(unity_SHAb, u_xlat2);
    u_xlat1.x = dot(u_xlat2.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.x = u_xlat1.x * 0.75 + 0.25;
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_5.xyz;
    u_xlat1.xyz = _LightColor0.xyz * u_xlat1.xxx + u_xlat16_4.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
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
uniform 	mediump vec4 unity_FogColor;
uniform 	float _Alpha;
uniform 	float _Deep;
uniform 	float _Fade;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  vec2 vs_TEXCOORD3;
in highp  vec3 vs_TEXCOORD1;
in highp  float vs_TEXCOORD4;
in mediump  vec3 vs_TEXCOORD2;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
mediump float u_xlat16_2;
bool u_xlatb2;
vec3 u_xlat3;
vec2 u_xlat4;
mediump vec3 u_xlat16_5;
vec3 u_xlat6;
mediump float u_xlat16_6;
float u_xlat7;
mediump float u_xlat16_7;
vec3 u_xlat8;
vec2 u_xlat9;
mediump vec3 u_xlat16_9;
mediump vec3 u_xlat16_11;
vec2 u_xlat12;
mediump float u_xlat16_12;
vec2 u_xlat13;
float u_xlat15;
bool u_xlatb15;
float u_xlat18;
bool u_xlatb18;
float u_xlat21;
mediump float u_xlat16_23;
void main()
{
    u_xlat0.x = (-vs_TEXCOORD0.x) * vs_TEXCOORD0.x + 1.0;
    u_xlat0.x = max(u_xlat0.x, 0.0);
    u_xlat1.xyz = vs_TEXCOORD0.xxy * vec3(0.349999994, 1.70000005, 0.899999976) + vs_TEXCOORD3.xyx;
    u_xlat1.w = vs_TEXCOORD3.y;
    u_xlat16_6 = textureLod(_MainTex, u_xlat1.xw, 0.0).x;
    u_xlat0.x = log2(u_xlat0.x);
    u_xlat0.x = u_xlat0.x * 0.800000012;
    u_xlat0.x = exp2(u_xlat0.x);
    u_xlat6.x = u_xlat16_6 * 0.899999976 + 0.550000012;
    u_xlat0.x = u_xlat6.x * u_xlat0.x;
    u_xlat6.x = _Deep * 0.300000012 + 0.159999996;
    u_xlat16_12 = texture(_MainTex, u_xlat1.yz).x;
    u_xlat0.x = (-u_xlat0.x) * u_xlat6.x + abs(vs_TEXCOORD0.y);
    u_xlatb18 = u_xlat0.x<0.0;
    if(u_xlatb18){
        u_xlat18 = dot(vs_TEXCOORD1.xyz, vs_TEXCOORD1.xyz);
        u_xlat18 = inversesqrt(u_xlat18);
        u_xlat1.xyz = vec3(u_xlat18) * vs_TEXCOORD1.xyz;
        u_xlat18 = max(u_xlat1.z, 0.349999994);
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat18);
        u_xlat1.xy = u_xlat1.xy * vec2(0.5, 0.899999976);
        u_xlat18 = _Deep * 0.620000005 + 0.280000001;
        u_xlat2.yw = vs_TEXCOORD3.yy;
        u_xlat13.xy = vs_TEXCOORD0.xy;
        u_xlat3.x = float(0.0);
        u_xlat3.y = float(1.40129846e-45);
        while(true){
            u_xlatb15 = 6<floatBitsToInt(u_xlat3.y);
            if(u_xlatb15){break;}
            u_xlat15 = float(floatBitsToInt(u_xlat3.y));
            u_xlat15 = u_xlat18 * u_xlat15;
            u_xlat9.y = u_xlat15 * 0.166666672;
            u_xlat4.xy = (-u_xlat1.xy) * u_xlat9.yy + vs_TEXCOORD0.xy;
            u_xlat21 = (-u_xlat4.x) * u_xlat4.x + 1.0;
            u_xlat21 = max(u_xlat21, 0.0);
            u_xlat2.x = u_xlat4.x * 0.349999994 + vs_TEXCOORD3.x;
            u_xlat16_2 = textureLod(_MainTex, u_xlat2.xy, 0.0).x;
            u_xlat21 = log2(u_xlat21);
            u_xlat21 = u_xlat21 * 0.800000012;
            u_xlat21 = exp2(u_xlat21);
            u_xlat2.x = u_xlat16_2 * 0.899999976 + 0.550000012;
            u_xlat2.x = u_xlat2.x * u_xlat21;
            u_xlat2.x = u_xlat6.x * u_xlat2.x;
            u_xlat2.x = max(u_xlat2.x, 0.00100000005);
            u_xlat2.x = abs(u_xlat4.y) / u_xlat2.x;
            u_xlat2.x = (-u_xlat2.x) * u_xlat2.x + 1.0;
            u_xlat2.x = max(u_xlat2.x, 0.0);
            u_xlat2.x = u_xlat18 * u_xlat2.x;
            u_xlatb2 = u_xlat9.y>=u_xlat2.x;
            if(u_xlatb2){
                u_xlat13.xy = u_xlat4.xy;
                u_xlat3.x = u_xlat9.y;
                break;
            }
            u_xlat9.x = intBitsToFloat(floatBitsToInt(u_xlat3.y) + 1);
            u_xlat13.xy = u_xlat4.xy;
            u_xlat3.xy = u_xlat9.yx;
        }
        u_xlat6.z = u_xlat3.x / u_xlat18;
        u_xlat6.z = clamp(u_xlat6.z, 0.0, 1.0);
        u_xlat1.xy = u_xlat13.xy * vec2(0.75, 0.5);
        u_xlat1.xy = u_xlat3.xx * vec2(0.400000006, 0.400000006) + u_xlat1.xy;
        u_xlat1.xy = u_xlat1.xy + vs_TEXCOORD3.xy;
        u_xlat16_9.xyz = texture(_MainTex, u_xlat1.xy).xyz;
        u_xlat16_5.x = u_xlat16_12 * 0.600000024 + 0.649999976;
        u_xlat16_5.xyz = u_xlat16_5.xxx * vec3(0.620000005, 0.379999995, 0.219999999);
        u_xlat16_23 = u_xlat16_12 + -0.300000012;
        u_xlat1.x = u_xlat16_23 * 0.119999997 + u_xlat3.x;
        u_xlat1.x = u_xlat1.x + -0.0500000007;
        u_xlat1.x = u_xlat1.x * 5.26315784;
        u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
        u_xlat7 = u_xlat1.x * -2.0 + 3.0;
        u_xlat1.x = u_xlat1.x * u_xlat1.x;
        u_xlat1.x = u_xlat1.x * u_xlat7;
        u_xlat3.xyz = u_xlat16_9.xyz * vec3(1.25, 1.25, 1.25) + (-u_xlat16_5.xyz);
        u_xlat3.xyz = u_xlat1.xxx * u_xlat3.xyz + u_xlat16_5.xyz;
        u_xlat1.x = (-u_xlat13.x) * u_xlat13.x + 1.0;
        u_xlat1.x = max(u_xlat1.x, 0.0);
        u_xlat2.z = u_xlat13.x * 0.349999994 + vs_TEXCOORD3.x;
        u_xlat16_7 = textureLod(_MainTex, u_xlat2.zw, 0.0).x;
        u_xlat1.x = log2(u_xlat1.x);
        u_xlat1.x = u_xlat1.x * 0.800000012;
        u_xlat1.x = exp2(u_xlat1.x);
        u_xlat7 = u_xlat16_7 * 0.899999976 + 0.550000012;
        u_xlat1.x = u_xlat7 * u_xlat1.x;
        u_xlat6.x = u_xlat6.x * u_xlat1.x;
        u_xlat6.x = max(u_xlat6.x, 0.00100000005);
        u_xlat1.xy = u_xlat13.xy * vec2(0.899999976, 0.699999988) + vs_TEXCOORD3.yx;
        u_xlat16_1.x = texture(_MainTex, u_xlat1.xy).x;
        u_xlat7 = _Deep + -0.720000029;
        u_xlat7 = u_xlat7 * 5.55555725;
        u_xlat7 = clamp(u_xlat7, 0.0, 1.0);
        u_xlat2.x = u_xlat7 * -2.0 + 3.0;
        u_xlat7 = u_xlat7 * u_xlat7;
        u_xlat7 = u_xlat7 * u_xlat2.x;
        u_xlat2.x = u_xlat6.z + -0.720000029;
        u_xlat2.x = u_xlat2.x * 7.14285803;
        u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
        u_xlat8.x = u_xlat2.x * -2.0 + 3.0;
        u_xlat2.x = u_xlat2.x * u_xlat2.x;
        u_xlat2.x = u_xlat2.x * u_xlat8.x;
        u_xlat7 = u_xlat7 * u_xlat2.x;
        u_xlat13.x = abs(u_xlat13.x) + -0.300000012;
        u_xlat2.x = u_xlat16_1.x + -0.349999994;
        u_xlat13.x = u_xlat2.x * 0.699999988 + u_xlat13.x;
        u_xlat13.x = u_xlat13.x + -0.0599999987;
        u_xlat13.x = u_xlat13.x * -8.33333397;
        u_xlat13.x = clamp(u_xlat13.x, 0.0, 1.0);
        u_xlat8.x = u_xlat13.x * -2.0 + 3.0;
        u_xlat13.x = u_xlat13.x * u_xlat13.x;
        u_xlat13.x = u_xlat13.x * u_xlat8.x;
        u_xlat7 = u_xlat13.x * u_xlat7;
        u_xlat6.x = abs(u_xlat13.y) / u_xlat6.x;
        u_xlat6.x = u_xlat6.x + -0.340000004;
        u_xlat6.x = u_xlat2.x * 0.800000012 + u_xlat6.x;
        u_xlat6.x = u_xlat6.x + -0.0799999982;
        u_xlat6.x = u_xlat6.x * -6.25;
        u_xlat6.x = clamp(u_xlat6.x, 0.0, 1.0);
        u_xlat13.x = u_xlat6.x * -2.0 + 3.0;
        u_xlat6.xz = u_xlat6.xz * u_xlat6.xz;
        u_xlat6.x = u_xlat6.x * u_xlat13.x;
        u_xlat6.x = u_xlat6.x * u_xlat7;
        u_xlat1.x = u_xlat16_1.x * 0.899999976 + 0.449999988;
        u_xlat7 = u_xlat6.x * 0.75;
        u_xlat1.xzw = u_xlat1.xxx * vec3(0.660000026, 0.519999981, 0.360000014) + (-u_xlat3.xyz);
        u_xlat1.xyz = vec3(u_xlat7) * u_xlat1.xzw + u_xlat3.xyz;
        u_xlat6.x = (-u_xlat6.x) * 0.600000024 + 1.0;
        u_xlat6.x = u_xlat6.x * u_xlat6.z;
        u_xlat6.x = u_xlat6.x * -0.699999988 + 1.0;
        u_xlat1.xyz = u_xlat6.xxx * u_xlat1.xyz;
        u_xlat16_1.xyz = u_xlat1.xyz;
        u_xlat6.x = 1.0;
    } else {
        u_xlat2.xy = vs_TEXCOORD0.xy * vec2(1.01999998, 1.04999995);
        u_xlat18 = dot(u_xlat2.xy, u_xlat2.xy);
        u_xlat18 = sqrt(u_xlat18);
        u_xlat18 = (-u_xlat18) + 1.0;
        u_xlat18 = max(u_xlat18, 0.0);
        u_xlat16_5.xyz = vec3(u_xlat16_12) + vec3(-0.349999994, 0.699999988, 0.600000024);
        u_xlat16_11.xz = u_xlat16_5.yy * vec2(0.25999999, 0.0120000001);
        u_xlat12.x = u_xlat16_5.x * 0.550000012 + u_xlat18;
        u_xlat12.x = u_xlat12.x + -0.0199999996;
        u_xlat12.x = u_xlat12.x * 2.08333349;
        u_xlat12.x = clamp(u_xlat12.x, 0.0, 1.0);
        u_xlat18 = u_xlat12.x * -2.0 + 3.0;
        u_xlat12.x = u_xlat12.x * u_xlat12.x;
        u_xlat12.x = u_xlat12.x * u_xlat18;
        u_xlat18 = (-u_xlat0.x) * 1.89999998 + 1.20000005;
        u_xlat18 = clamp(u_xlat18, 0.0, 1.0);
        u_xlat0.z = u_xlat18 * u_xlat12.x;
        u_xlat0.x = u_xlat0.x + -0.075000003;
        u_xlat0.x = u_xlat0.x * -13.333333;
        u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
        u_xlat18 = u_xlat0.x * -2.0 + 3.0;
        u_xlat0.x = u_xlat0.x * u_xlat0.x;
        u_xlat0.x = u_xlat0.x * u_xlat18;
        u_xlat12.xy = u_xlat0.zx * vec2(0.850000024, 0.850000024);
        u_xlat2.xyz = u_xlat16_5.zzz * vec3(0.550000012, 0.200000003, 0.129999995) + (-u_xlat16_11.xzz);
        u_xlat1.xyz = u_xlat12.yyy * u_xlat2.xyz + u_xlat16_11.xzz;
        u_xlat6.x = max(u_xlat0.x, u_xlat12.x);
        u_xlat16_1.xyz = u_xlat1.xyz;
    }
    u_xlat0.x = u_xlat6.x * _Alpha;
    u_xlat0.w = u_xlat0.x * _Fade;
    u_xlat2.x = vs_TEXCOORD4;
    u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
    u_xlat8.xyz = u_xlat16_1.xyz * vs_TEXCOORD2.xyz + (-unity_FogColor.xyz);
    u_xlat0.xyz = u_xlat2.xxx * u_xlat8.xyz + unity_FogColor.xyz;
    SV_Target0 = u_xlat0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" "STEREO_MULTIVIEW_ON" }
"// 9354 bytes of SPIR-V for Vulkan, which is not text"
}
}
}
}
}